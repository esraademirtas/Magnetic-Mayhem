using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private Camera mainCamera;
    private float lastPlaceTime = 0f; 

    private void Start()
    {
        mainCamera = Camera.main;
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            HandlePlacement();
        }
    }

    private void HandlePlacement()
    {
        if (Time.time - lastPlaceTime < 0.2f) return;

        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit) && hit.collider.gameObject == gameObject)
        {
            Vector3 dropPosition = hit.point;
            
            // 🚨 KESİN ÇÖZÜM: Taşlar büyüdüğü (1.8 scale) için artık onları havadan (1.5 birim yukarıdan) bırakıyoruz!
            // Artık tıkladığında masanın İÇİNE saplanmayacaklar, havadan ahşap zemine düşecekler.
            dropPosition.y = hit.point.y + 1.5f;

            if (GameManager.Instance.TryPlaceStone())
            {
                Instantiate(GameManager.Instance.magnetStonePrefab, dropPosition, Quaternion.identity);
                lastPlaceTime = Time.time; 
            }
        }
    }
}