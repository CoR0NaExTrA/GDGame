using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private string gameSceneName = "TestScene";
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameObject mainMenu;

    public void PlayGame()
    {
        GameSession.Instance.StartNewGame(gameSceneName);
        SceneManager.LoadScene(gameSceneName);
    }

    public void OpenSettings()
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(true);
        if (mainMenu != null)
            mainMenu.SetActive(false);
    }

    public void ContinueGame()
    {
        SaveLoadStatus status = GameSession.Instance.LoadGame();
        if (status == SaveLoadStatus.Loaded)
        {
            string sceneToLoad = string.IsNullOrEmpty(GameSession.Instance.CurrentLocation)
                ? gameSceneName
                : GameSession.Instance.CurrentLocation;

            SceneManager.LoadScene(sceneToLoad);
        }
    }

    public void CloseSettings()
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(false);
        if (mainMenu != null)
            mainMenu.SetActive(true);
    }

    public void QuitGame()
    {
        Application.Quit();
        #if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
}
