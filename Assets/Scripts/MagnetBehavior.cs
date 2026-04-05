using UnityEngine;
using System.Collections;

public class MagnetBehavior : MonoBehaviour
{
    [Header("Mıknatıs Ayarları")]
    public float pullForce = 3500f; 
    public float maxPullDistance = 4.5f; 
    public float rotationForce = 2000f; 
    
    [Header("Eliptik Sınır Ayarları")]
    public float maxBoundaryRadiusX = 13.5f; 
    public float maxBoundaryRadiusZ = 9.0f;  

    [Header("Ses ve Efektler")]
    public AudioClip collisionSound; 
    public GameObject collisionEffectPrefab; 

    private Rigidbody rb;
    private AudioSource audioSource; 
    private bool isDestroyed = false;
    
    public bool isBeingPulled = false; 
    private Transform tableTransform; 

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        audioSource = GetComponent<AudioSource>();
        
        rb.mass = 2f; 
        
        GameObject table = GameObject.Find("OyunZemini");
        if (table != null) tableTransform = table.transform;
    }

    private void FixedUpdate()
    {
        if (isDestroyed) return;

        if (rb.linearVelocity.magnitude > 15f)
        {
            rb.linearVelocity = rb.linearVelocity.normalized * 15f;
        }

        if (isBeingPulled)
        {
            rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
            rb.linearDamping = 0.5f; 
        }
        else
        {
            rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ | RigidbodyConstraints.FreezePositionX | RigidbodyConstraints.FreezePositionZ;
            rb.linearDamping = 4.0f; 
        }

        if (tableTransform != null)
        {
            Vector3 stonePos = transform.position;
            Vector3 centerPos = tableTransform.position;
            
            float dx = stonePos.x - centerPos.x;
            float dz = stonePos.z - centerPos.z;

            float ellipseValue = (dx * dx) / (maxBoundaryRadiusX * maxBoundaryRadiusX) + (dz * dz) / (maxBoundaryRadiusZ * maxBoundaryRadiusZ);

            if (ellipseValue > 1.0f)
            {
                float angle = Mathf.Atan2(dz, dx);
                Vector3 clampedPos = centerPos + new Vector3(Mathf.Cos(angle) * maxBoundaryRadiusX, 0, Mathf.Sin(angle) * maxBoundaryRadiusZ);
                clampedPos.y = stonePos.y;
                transform.position = clampedPos;
            }
        }

        isBeingPulled = false;
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Magnet") && other.gameObject != gameObject)
        {
            float distance = Vector3.Distance(transform.position, other.transform.position);
            
            if (distance <= maxPullDistance)
            {
                isBeingPulled = true; 
                
                MagnetBehavior otherMb = other.GetComponent<MagnetBehavior>();
                if (otherMb != null) otherMb.isBeingPulled = true; 

                Rigidbody otherRb = other.GetComponent<Rigidbody>();
                if (otherRb != null)
                {
                    Vector3 directionToOther = transform.position - other.transform.position;
                    otherRb.AddForce(directionToOther.normalized * pullForce * Time.deltaTime);

                    Vector3 turnTorque = Vector3.Cross(other.transform.up, directionToOther.normalized);
                    otherRb.AddTorque(turnTorque * rotationForce * Time.deltaTime);
                }
            }
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Magnet") && !isDestroyed)
        {
            isDestroyed = true; 
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;

            if (collisionEffectPrefab != null)
                Instantiate(collisionEffectPrefab, collision.contacts[0].point, Quaternion.identity);

            if (audioSource != null && collisionSound != null)
                audioSource.PlayOneShot(collisionSound);

            StartCoroutine(StickAndDestroyRoutine());
        }
    }

    private IEnumerator StickAndDestroyRoutine()
    {
        yield return new WaitForSeconds(0.8f);
        GameManager.Instance.GivePenaltyStone();
        Destroy(gameObject);
    }
}