using UnityEngine;
using UnityEngine.SceneManagement;

public class sceneManager : MonoBehaviour
{
    public static sceneManager Instance;
    private const string UnlockedLevelsKey = "UnlockedLevels";
    private const string RetrySceneKey = "LastPlayedLevelScene";

    private void Awake()
    {
        Instance = this;
    }

    //List of Scenes in the build Index, make sure they are in ORDER.
    public enum Scene
    {
        MainMenu,
        Level_1,
        GameOver,
        ClearLevel,
    }

    //List of Scene Functions.

    //Used to refrence any specific scene on the build index.
    public void LoadScene(Scene scene)
    {
        SceneManager.LoadScene(scene.ToString());
    }

    public void LoadLevel(string sceneName)
    {
        if (string.IsNullOrWhiteSpace(sceneName))
        {
            Debug.LogError("Level scene name is empty!");
            return;
        }

        // Verify that the requested scene exists in Build Settings.
        if (!Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogError(
                $"Scene '{sceneName}' cannot be loaded. Check Build Settings."
            );
            return;
        }

        SceneManager.LoadScene(sceneName);
    }

    public void LoadLevelClear()
    {
        SceneManager.LoadScene(Scene.ClearLevel.ToString());
    }

    //Loads next Scene in build index.
    public void LoadNextScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }


    //Loads the Main Menu Scene.
    public void LoadMainMenu()
    {
        SceneManager.LoadScene(Scene.MainMenu.ToString());
    }


    public void LoadGameOver()
    {
        SceneManager.LoadScene(Scene.GameOver.ToString());
    }

    //Restarts the current Scene.
    public void RestartScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void CompleteLevel(int completedLevelNumber)
    {
        int currentlyUnlocked = PlayerPrefs.GetInt(UnlockedLevelsKey, 1);

        //Prevent completing of a level not in order:
        if (completedLevelNumber > currentlyUnlocked)
        {
            Debug.LogWarning("Attempted to complete a locked level.");
        }
        else
        {
            //Increment Next Level:
            int nextLevel = completedLevelNumber + 1;

            //Update Currently Unlocked Level:
            if (nextLevel > currentlyUnlocked)
            {
                PlayerPrefs.SetInt(UnlockedLevelsKey, nextLevel);
                PlayerPrefs.Save();

                Debug.Log($"Level {nextLevel} Unlocked!");
            }
        }
    }

    public void SaveCurrentLevelForRetry()
    {
        // Get the currently active scene.
        string currentSceneName = SceneManager.GetActiveScene().name;

        // Store the scene name for replay.
        PlayerPrefs.SetString(RetrySceneKey, currentSceneName);
        PlayerPrefs.Save();

        Debug.Log($"Saved level for retry: {currentSceneName}");
    }

    public void RetryLastLevel()
    {
        // Retrieve previously saved scene name.
        string sceneName = PlayerPrefs.GetString(RetrySceneKey, "");

        // Validate saved scene.
        if (string.IsNullOrWhiteSpace(sceneName))
        {
            Debug.LogError("No previous level found for retry!");
            LoadMainMenu();
            return;
        }

        // Verify scene exists in Build Profiles.
        if (!Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogError($"Cannot load saved level: {sceneName}");
            return;
        }

        // Load the previous gameplay level.
        LoadLevel(sceneName);
    }
}
