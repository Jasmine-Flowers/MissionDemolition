using UnityEngine;
using UnityEngine.UI;

public class SimpleDifficultyButtons : MonoBehaviour
{
    public Button easyButton;
    public Button mediumButton;
    public Button hardButton;

    void Start()
    {
        easyButton.onClick.AddListener(() => SetDifficulty(DifficultyManager.Difficulty.Easy));
        mediumButton.onClick.AddListener(() => SetDifficulty(DifficultyManager.Difficulty.Medium));
        hardButton.onClick.AddListener(() => SetDifficulty(DifficultyManager.Difficulty.Hard));
    }

    void SetDifficulty(DifficultyManager.Difficulty diff)
    {
        DifficultyManager.SetDifficulty(diff);
        Debug.Log("Difficulty set to: " + diff);
        
        MissionDemolition mission = FindObjectOfType<MissionDemolition>();
        if (mission != null)
        {
            mission.ResetLevel();
        }
    }
}