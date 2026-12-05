using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [field: SerializeField] private string GameSceneName = "TestScene";
    [field: SerializeField] private GameObject SettingsPanel;
    [field: SerializeField] private GameObject MainMenuPanel;

    public void PlayGame()
    {
        GameSession.Instance.StartNewGame(GameSceneName);
        SceneManager.LoadScene(GameSceneName);
    }

    public void OpenSettings()
    {
        if (SettingsPanel != null)
            SettingsPanel.SetActive(true);
        if (MainMenuPanel != null)
            MainMenuPanel.SetActive(false);
    }

    public void ContinueGame()
    {
        SaveLoadStatus status = GameSession.Instance.LoadGame();
        if (status == SaveLoadStatus.Loaded)
        {
            string sceneToLoad = string.IsNullOrEmpty(GameSession.Instance.CurrentLocation)
                ? GameSceneName
                : GameSession.Instance.CurrentLocation;

            SceneManager.LoadScene(sceneToLoad);
        }
    }

    public void CloseSettings()
    {
        if (SettingsPanel != null)
            SettingsPanel.SetActive(false);
        if (MainMenuPanel != null)
            MainMenuPanel.SetActive(true);
    }

    public void QuitGame()
    {
        Application.Quit();
        #if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
}
