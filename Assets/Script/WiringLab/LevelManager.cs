using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    public static LevelManager instance;

    public enum LevelType
    {
        Level_1L1SW,
        Level_2L2GANGSW,
        Level_3L3GANGSW,
        // Add more levels as needed
    }

    public LevelType currentLevel;

    void Awake()
    {
        // Singleton Pattern
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject); // Keep it across scenes
        }
        else
        {
            Destroy(gameObject);
        }

    }



    public bool IsCurrentLevel(LevelType levelType)
    {
        return currentLevel == levelType;
    }


    public void RestartLevel()
    {
        Scene currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentScene.name);
    }


}
