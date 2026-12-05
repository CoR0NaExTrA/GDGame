using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PauseMenuCanvasView : MonoBehaviour
{
    [Header("Панели")]
    [field: SerializeField] private GameObject PausePanel;
    [field: SerializeField] private string MainMenuSceneName = "MainMenuScene";

    [Header("Кнопки")]
    [field: SerializeField] private Button ResumeButton;
    [field: SerializeField] private Button SaveButton;
    [field: SerializeField] private Button LoadButton;
    [field: SerializeField] private Button MainMenuButton;

    private InteractionSystem interactionSystem;
    public bool IsOpen => PausePanel != null && PausePanel.activeSelf;

    private void Awake()
    {
        interactionSystem = FindFirstObjectByType<InteractionSystem>();

        if (PausePanel != null)
            PausePanel.SetActive(false);

        if (ResumeButton != null)
            ResumeButton.onClick.AddListener(Close);

        if (SaveButton != null)
            SaveButton.onClick.AddListener(OnSaveClicked);

        if (LoadButton != null)
            LoadButton.onClick.AddListener(OnLoadClicked);

        if (MainMenuButton != null)
           MainMenuButton.onClick.AddListener(OnMainMenuClicked);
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
        if (PausePanel == null)
            return;

        PausePanel.SetActive(true);

        if (LoadButton != null)
            LoadButton.interactable = SaveSystem.HasSave();

        if (interactionSystem != null)
            interactionSystem.SetModalLock(true);
    }

    public void Close()
    {
        if (PausePanel == null)
            return;

        PausePanel.SetActive(false);

        if (interactionSystem != null)
            interactionSystem.SetModalLock(false);
    }

    private void OnSaveClicked()
    {
        if (GameSession.Instance == null)
            return;

        GameSession.Instance.SaveGame();
        UIManager.ShowToast("Игра сохранена");

        if (LoadButton != null)
            LoadButton.interactable = SaveSystem.HasSave();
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

        SceneManager.LoadScene(MainMenuSceneName);
    }
}
