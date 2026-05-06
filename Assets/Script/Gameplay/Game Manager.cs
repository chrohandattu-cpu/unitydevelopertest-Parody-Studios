using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    private int totalCubes;
    private int collectedCubes;
    [Header("UI")]
    public TextMeshProUGUI cubeCounterText;
    public TextMeshProUGUI ResultText;
    public GameObject Result;
    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        // Count all collectible cubes in scene
        totalCubes = FindObjectsOfType<CollectibleCube>().Length;
        UpdateCubeUI();
        Debug.Log("Total Cubes: " + totalCubes);
        Result.SetActive(false);
    }
    void UpdateCubeUI()
    {
        cubeCounterText.text = collectedCubes + " / " + totalCubes;
    }
    public void CollectCube()
    {
        collectedCubes++;
        UpdateCubeUI();
        Debug.Log("Collected Cubes: " + collectedCubes);

        // Win condition
        if (collectedCubes >= totalCubes)
        {
            WinGame();
        }
    }

    void WinGame()
    {
        Debug.Log("YOU WIN!");
        Result.SetActive(true);
        ResultText.text = "YOU WIN!";
        Time.timeScale = 0;
    }

    public void GameOver()
    {
        Debug.Log("GAME OVER!");
        Result.SetActive(true);
        ResultText.text = "GAME OVER!";
        Time.timeScale = 0;
    }
    public void Retry()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        Time.timeScale = 1;
    }
}