using UnityEngine;
using TMPro;
using System.Collections.Generic; 
using System.Collections;
using UnityEngine.SceneManagement; 

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Oyun Ayarları")]
    public int totalStonesPerPlayer = 12;
    public GameObject magnetStonePrefab;
    public float turnDuration = 5.0f; 

    [Header("Ses Ayarları")]
    public AudioSource bgmSource;
    public AudioSource sfxSource;
    public AudioClip backgroundMusic;
    public AudioClip placeStoneSound;
    public AudioClip penaltySound;
    public AudioClip winSound; 
    public AudioClip turnSwitchSound; 

    [Header("Arayüz (UI) Bağlantıları")]
    public TextMeshProUGUI player1TextUI;
    public TextMeshProUGUI player2TextUI;
    public TextMeshProUGUI player1ArrowUI;
    public TextMeshProUGUI player2ArrowUI;
    public TextMeshProUGUI timerTextUI; 

    [Header("Oyun Sonu / Başlangıç Panelleri")]
    public GameObject startPanelUI; 
    public UnityEngine.UI.Image loadingBarFillImage; 
    public GameObject gameOverPanelUI; 
    public TextMeshProUGUI winnerTextUI; 

    private int player1Stones;
    private int player2Stones;
    private int activePlayer = 1;
    private int lastPlayer = 1;
    private bool isGameOver = false;
    private bool isGameStarted = false; 
    private float currentTurnTime;

    private List<GameObject> p1VisualStones = new List<GameObject>();
    private List<GameObject> p2VisualStones = new List<GameObject>();

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        InitializeGame(true); 
        SetupBackgroundMusic();
    }

    private void Update()
    {
        if (isGameStarted && !isGameOver)
        {
            UpdateTurnTimer();
        }
    }

    private void UpdateTurnTimer()
    {
        currentTurnTime -= Time.deltaTime;

        if (currentTurnTime < 0) currentTurnTime = 0;

        int minutes = Mathf.FloorToInt(currentTurnTime / 60);
        int seconds = Mathf.FloorToInt(currentTurnTime % 60);

        if (timerTextUI != null)
        {
            timerTextUI.text = string.Format("{0:00}:{1:00}", minutes, seconds);
        }

        if (currentTurnTime <= 0)
        {
            SwitchPlayer();
        }
    }

    private void InitializeGame(bool preStartMode)
    {
        player1Stones = totalStonesPerPlayer;
        player2Stones = totalStonesPerPlayer;
        activePlayer = 1;
        lastPlayer = 1;
        isGameOver = false;
        
        UpdateUI();
        UpdatePhysicalInventory(); 

        if(startPanelUI != null) startPanelUI.SetActive(preStartMode);
        if(gameOverPanelUI != null) gameOverPanelUI.SetActive(false); 

        if (preStartMode)
        {
            isGameStarted = false; 
            StartCoroutine(StartGameSequence()); 
        }
        else
        {
            isGameStarted = true;
            ResetTimer(); 
        }
    }

    private IEnumerator StartGameSequence()
    {
        if(loadingBarFillImage != null) loadingBarFillImage.fillAmount = 0f; 

        float loadingTime = 0f;
        while (loadingTime < 3.0f)
        {
            loadingTime += Time.deltaTime;
            if(loadingBarFillImage != null) loadingBarFillImage.fillAmount = loadingTime / 3.0f;
            yield return null; 
        }

        isGameStarted = true; 
        if(startPanelUI != null) startPanelUI.SetActive(false); 
        ResetTimer(); 
        UpdateUI();
    }

    private void ResetTimer()
    {
        currentTurnTime = turnDuration;
    }

    public bool TryPlaceStone()
    {
        if (!isGameStarted || isGameOver) return false;

        if (activePlayer == 1)
        {
            if (player1Stones > 0)
            {
                player1Stones--;
                lastPlayer = 1;
                PlaySFX(placeStoneSound);
                UpdateUI();
                UpdatePhysicalInventory(); 
                CheckWinCondition();
                if (!isGameOver) SwitchPlayer();
                return true;
            }
        }
        else
        {
            if (player2Stones > 0)
            {
                player2Stones--;
                lastPlayer = 2;
                PlaySFX(placeStoneSound);
                UpdateUI();
                UpdatePhysicalInventory(); 
                CheckWinCondition();
                if (!isGameOver) SwitchPlayer();
                return true;
            }
        }
        return false;
    }

    private void SwitchPlayer()
    {
        activePlayer = (activePlayer == 1) ? 2 : 1;
        ResetTimer();
        UpdateUI();
        PlaySFX(turnSwitchSound); 
    }

    public void GivePenaltyStone()
    {
        if (lastPlayer == 1) player1Stones++;
        else player2Stones++;
        
        PlaySFX(penaltySound);
        UpdateUI();
        UpdatePhysicalInventory(); 
    }

    private void PlaySFX(AudioClip clip)
    {
        if (sfxSource != null && clip != null) sfxSource.PlayOneShot(clip);
    }

    private void SetupBackgroundMusic()
    {
        if (bgmSource != null && backgroundMusic != null)
        {
            bgmSource.clip = backgroundMusic;
            bgmSource.loop = true;
            bgmSource.volume = 0.3f;
            bgmSource.Play();
        }
    }

    private void UpdateUI()
    {
        if (player1TextUI != null) player1TextUI.text = "Player 1: " + player1Stones;
        if (player2TextUI != null) player2TextUI.text = "Player 2: " + player2Stones;

        if (player1ArrowUI != null && player2ArrowUI != null)
        {
            if (isGameOver || !isGameStarted)
            {
                player1ArrowUI.gameObject.SetActive(false);
                player2ArrowUI.gameObject.SetActive(false);
            }
            else
            {
                bool isP1Turn = (activePlayer == 1);
                player1ArrowUI.gameObject.SetActive(isP1Turn);
                player2ArrowUI.gameObject.SetActive(!isP1Turn);
            }
        }
    }

    private void UpdatePhysicalInventory()
    {
        // Eski görsel taşları temizle
        foreach(var s in p1VisualStones) if(s != null) Destroy(s);
        foreach(var s in p2VisualStones) if(s != null) Destroy(s);
        p1VisualStones.Clear();
        p2VisualStones.Clear();

        // --- Player 1 (Sol Taraf - 2'li Sütun Dizilimi) ---
        for(int i = 0; i < player1Stones; i++)
        {
            int sutunSayisi = 2; // Yan yana kaç taş olacağını buradan ayarlayabilirsin (istersen 3 yap)
            int row = i / sutunSayisi; // Satır hesabı
            int col = i % sutunSayisi; // Sütun hesabı

            // -24'ten başlar, yan yana (col) 2.2 birim, aşağıya (row) 2.2 birim kayarak dizer
            float xPos = -28.0f + (col * 4.2f);
            float zPos = 4.0f - (row * 2.2f); // 4.0'dan başlar aşağı iner

            Vector3 pos = new Vector3(xPos, 2.0f, zPos);
            GameObject stone = Instantiate(magnetStonePrefab, pos, Quaternion.identity);
            DisablePhysicsForInventory(stone);
            p1VisualStones.Add(stone);
        }

        // --- Player 2 (Sağ Taraf - 2'li Sütun Dizilimi) ---
        for(int i = 0; i < player2Stones; i++)
        {
            int sutunSayisi = 2; 
            int row = i / sutunSayisi; 
            int col = i % sutunSayisi; 

            // 24'ten başlar, merkeze doğru (eksi yönde) yan yana dizer
            float xPos = 28.0f - (col * 4.2f);
            float zPos = 4.0f - (row * 2.2f);

            Vector3 pos = new Vector3(xPos, 2.0f, zPos);
            GameObject stone = Instantiate(magnetStonePrefab, pos, Quaternion.identity);
            DisablePhysicsForInventory(stone);
            p2VisualStones.Add(stone);
        }
    }

    private void DisablePhysicsForInventory(GameObject stone)
    {
        stone.tag = "Untagged"; 
        
        MagnetBehavior mb = stone.GetComponent<MagnetBehavior>();
        if(mb != null) Destroy(mb);
        
        Rigidbody rb = stone.GetComponent<Rigidbody>();
        if(rb != null) Destroy(rb);
        
        Collider[] colliders = stone.GetComponentsInChildren<Collider>();
        foreach(var c in colliders) Destroy(c);
    }

    private void CheckWinCondition()
    {
        if (player1Stones <= 0)
        {
            isGameOver = true;
            ShowGameOver("PLAYER 1 WINS!");
        }
        else if (player2Stones <= 0)
        {
            isGameOver = true;
            ShowGameOver("PLAYER 2 WINS!");
        }
    }

    private void ShowGameOver(string winnerText)
    {
        if (gameOverPanelUI != null)
        {
            gameOverPanelUI.SetActive(true); 
            if(winnerTextUI != null) winnerTextUI.text = winnerText; 
            
            if (bgmSource != null && winSound != null)
            {
                bgmSource.Stop(); 
                PlaySFX(winSound); 
            }
        }
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}