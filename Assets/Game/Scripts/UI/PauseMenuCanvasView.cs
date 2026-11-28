using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PauseMenuCanvasView : MonoBehaviour
{
    [Header("Панели")]
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private string mainMenuSceneName = "MainMenuScene";

    [Header("Кнопки")]
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button saveButton;
    [SerializeField] private Button loadButton;
    [SerializeField] private Button mainMenuButton;

    private InteractionSystem interactionSystem;
    public bool IsOpen => pausePanel != null && pausePanel.activeSelf;

    private void Awake()
    {
        interactionSystem = FindFirstObjectByType<InteractionSystem>();

        if (pausePanel != null)
            pausePanel.SetActive(false);

        if (resumeButton != null)
            resumeButton.onClick.AddListener(Close);

        if (saveButton != null)
            saveButton.onClick.AddListener(OnSaveClicked);

        if (loadButton != null)
            loadButton.onClick.AddListener(OnLoadClicked);

        if (mainMenuButton != null)
            mainMenuButton.onClick.AddListener(OnMainMenuClicked);
    }

    public void Toggle()
    {
        if (IsOpen)
            Close();
        else
            Open();
    }

    public void Open()
    {
        if (pausePanel == null)
            return;

        pausePanel.SetActive(true);

        if (loadButton != null)
            loadButton.interactable = SaveSystem.HasSave();

        if (interactionSystem != null)
            interactionSystem.SetModalLock(true);
    }

    public void Close()
    {
        if (pausePanel == null)
            return;

        pausePanel.SetActive(false);

        if (interactionSystem != null)
            interactionSystem.SetModalLock(false);
    }

    private void OnSaveClicked()
    {
        if (GameSession.Instance == null)
            return;

        GameSession.Instance.SaveGame();
        UIManager.ShowToast("Игра сохранена");

        if (loadButton != null)
            loadButton.interactable = SaveSystem.HasSave();
    }

    private void OnLoadClicked()
    {
        if (GameSession.Instance == null)
            return;

        SaveLoadStatus status = GameSession.Instance.LoadGame();
        if (status == SaveLoadStatus.Loaded)
        {
            Close();
            UIManager.ShowToast("Сохранение загружено");

            string targetScene = GameSession.Instance.CurrentLocation;
            if (!string.IsNullOrEmpty(targetScene) && SceneManager.GetActiveScene().name != targetScene)
            {
                SceneManager.LoadScene(targetScene);
            }
        }
        else if (status == SaveLoadStatus.Corrupt)
        {
            UIManager.ShowToast("Файл сохранения повреждён");
        }
        else
        {
            UIManager.ShowToast("Сохранение не найдено");
        }
    }

    private void OnMainMenuClicked()
    {
        if (interactionSystem != null)
            interactionSystem.SetModalLock(false);

        SceneManager.LoadScene(mainMenuSceneName);
    }
}
