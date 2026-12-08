using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Ustawienia planszy (zakres losowania)")]
    public Vector2 mapMin = new Vector2(-8f, -8f);
    public Vector2 mapMax = new Vector2(8f, 8f);
    public float minDistanceFromPlayer = 2.5f;
    public float checkRadius = 0.7f;

    [Header("Co losujemy")]
    public GameObject mousePrefab;
    public int miceCount = 5;
    public GameObject[] obstaclePrefabs;
    public int obstaclesCount = 12;
    public GameObject holePrefab;
    public int holesCount = 4;

    [Header("Interfejs (UI)")]
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI counterText;
    public GameObject winPanel;
    public TextMeshProUGUI winTimeText;
    public GameObject startPanel;

    private int collectedMice = 0;
    private float elapsedTime = 0f;
    private bool isGameActive = true;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        Time.timeScale = 0f;
        isGameActive = false;

        if (startPanel != null) startPanel.SetActive(true);
        if (winPanel != null) winPanel.SetActive(false);

        SpawnObjects(obstaclePrefabs, obstaclesCount);
        SpawnObjects(new GameObject[] { holePrefab }, holesCount);
        SpawnObjects(new GameObject[] { mousePrefab }, miceCount);

        UpdateUI();
    }

    void Update()
    {
        if (!isGameActive) return;

        elapsedTime += Time.deltaTime;
        if (timerText != null)
        {
            timerText.text = "Czas: " + elapsedTime.ToString("F1") + " s";
        }
    }

    void SpawnObjects(GameObject[] prefabs, int count)
    {
        if (prefabs == null || prefabs.Length == 0) return;

        for (int i = 0; i < count; i++)
        {
            Vector2 spawnPos = GetRandomFreePosition();
            if (spawnPos != Vector2.zero)
            {
                GameObject prefabToSpawn = prefabs[Random.Range(0, prefabs.Length)];
                Instantiate(prefabToSpawn, spawnPos, Quaternion.identity);
            }
        }
    }

    Vector2 GetRandomFreePosition()
    {
        for (int attempt = 0; attempt < 30; attempt++)
        {
            float x = Random.Range(mapMin.x, mapMax.x);
            float y = Random.Range(mapMin.y, mapMax.y);
            Vector2 candidate = new Vector2(x, y);

            if (Vector2.Distance(candidate, Vector2.zero) < minDistanceFromPlayer)
                continue;

            if (Physics2D.OverlapCircle(candidate, checkRadius) == null)
                return candidate;
        }
        return Vector2.zero;
    }

    public void CollectMouse()
    {
        if (!isGameActive) return;

        collectedMice++;
        UpdateUI();

        if (collectedMice >= miceCount)
        {
            WinGame();
        }
    }

    void UpdateUI()
    {
        if (counterText != null)
        {
            counterText.text = "Myszy: " + collectedMice + " / " + miceCount;
        }
    }

    void WinGame()
    {
        isGameActive = false;
        Time.timeScale = 0f;

        if (winPanel != null) winPanel.SetActive(true);
        if (winTimeText != null)
        {
            winTimeText.text = "Twój czas: " + elapsedTime.ToString("F2") + " s";
        }
    }

    public void StartGame()
    {
        if (startPanel != null) startPanel.SetActive(false);
        isGameActive = true;
        Time.timeScale = 1f;
    }
    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}