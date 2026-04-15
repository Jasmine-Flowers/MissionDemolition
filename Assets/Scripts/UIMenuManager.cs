using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class UIMenuManager : MonoBehaviour
{
    public GameObject menuPanel;        // The panel with buttons
    public Button easyButton;
    public Button mediumButton;
    public Button hardButton;
    public Button resumeButton;         // Optional: to close menu without resetting
    public GameObject winLossPanel;     // Panel shown on win/loss
    public Text winLossText;             // Text inside that panel
    public Button backToMenuButton;      // Button to go back to main menu

    private bool isMenuOpen = false;
    private string currentSceneName;

    void Start()
    {
        currentSceneName = SceneManager.GetActiveScene().name;
        
        // Set up button listeners
        easyButton.onClick.AddListener(() => SetDifficultyAndReset(DifficultyManager.Difficulty.Easy));
        mediumButton.onClick.AddListener(() => SetDifficultyAndReset(DifficultyManager.Difficulty.Medium));
        hardButton.onClick.AddListener(() => SetDifficultyAndReset(DifficultyManager.Difficulty.Hard));
        
        if (resumeButton != null)
            resumeButton.onClick.AddListener(CloseMenu);
            
        if (backToMenuButton != null)
            backToMenuButton.onClick.AddListener(BackToMainMenu);
        
        // Start with menu closed
        CloseMenu();
        if (winLossPanel != null) winLossPanel.SetActive(false);
    }

    void Update()
    {
        // Press Escape to open/close menu
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isMenuOpen)
                CloseMenu();
            else
                OpenMenu();
        }
    }

    void SetDifficultyAndReset(DifficultyManager.Difficulty newDiff)
    {
        DifficultyManager.SetDifficulty(newDiff);
        CloseMenu();
        
        // Reset the current scene (restart game with new difficulty)
        SceneManager.LoadScene(currentSceneName);
    }

    void OpenMenu()
    {
        menuPanel.SetActive(true);
        isMenuOpen = true;
        Time.timeScale = 0f; // Pause the game
    }

    void CloseMenu()
    {
        menuPanel.SetActive(false);
        isMenuOpen = false;
        Time.timeScale = 1f; // Unpause
    }
    
    void BackToMainMenu()
    {
        Time.timeScale = 1f;
        // Load your main menu scene (create one or use same scene reset)
        SceneManager.LoadScene(currentSceneName); // Or change to "MainMenu" if you make one
    }
    
    public void ShowWinPanel()
    {
        if (winLossPanel != null)
        {
            winLossText.text = "YOU WIN!";
            winLossPanel.SetActive(true);
            Time.timeScale = 0f;
        }
    }
    
    public void ShowLossPanel()
    {
        if (winLossPanel != null)
        {
            winLossText.text = "GAME OVER!";
            winLossPanel.SetActive(true);
            Time.timeScale = 0f;
        }
    }
}