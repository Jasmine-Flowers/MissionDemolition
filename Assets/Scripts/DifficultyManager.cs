using UnityEngine;

public static class DifficultyManager
{
    public enum Difficulty { Easy, Medium, Hard }
    public static Difficulty currentDifficulty = Difficulty.Easy;
    
    public static void SetDifficulty(Difficulty newDiff)
    {
        currentDifficulty = newDiff;
        Debug.Log("Difficulty set to: " + currentDifficulty);
    }
}