using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private Text onboardText;
    [SerializeField] private Text rescuedText;
    [SerializeField] private Text messageText;
    [Header("Rules")]
    [SerializeField] private int maxOnboard = 3;

    private int onboardCount = 0;
    private int rescuedCount = 0;
    private int totalSoldiersInScene = 0;

    private bool gameOver = false;
    private bool gameWon = false;

    private void Start()
    {
        totalSoldiersInScene = GameObject.FindGameObjectsWithTag("Soldier").Length;

        gameOver = false;
        gameWon = false;

        if (messageText != null) messageText.text = "";
        RefreshUI();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    public bool IsGameActive()
    {
        return !gameOver && !gameWon;
    }
    
    public bool CanPickUpSoldier()
    {
        return !gameOver && !gameWon && onboardCount < maxOnboard;
    }

    public void PickUpSoldier()
    {
        if (!CanPickUpSoldier()) return;

        onboardCount++;
        RefreshUI();
    }

    public void ShowFull()
    {
        if (messageText != null)
            messageText.text = "FULL!";
    }
    
    public void DeliverToHospital()
    {
        if (gameOver || gameWon) return;
        if (onboardCount <= 0) return;

        rescuedCount += onboardCount;
        onboardCount = 0;

        RefreshUI();

        if (rescuedCount >= totalSoldiersInScene)
        {
            WinGame();
        }
    }

    public void GameOver()
    {
        if (gameOver || gameWon) return;

        gameOver = true;
        if (messageText != null) messageText.text = "GAME OVER";
    }

    private void WinGame()
    {
        gameWon = true;
        if (messageText != null) messageText.text = "YOU WIN!Press R to replay";
    }

    public int GetOnboardCount()
    {
        return onboardCount;
    }
    
    private void RefreshUI()
    {
        if (onboardText != null)
            onboardText.text = $" {onboardCount}/{maxOnboard}";

        if (rescuedText != null)
            rescuedText.text = $"Rescued: {rescuedCount}";
    }
}