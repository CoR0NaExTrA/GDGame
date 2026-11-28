using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    private static UIManager instance;

    [Header("Canvas UI")]
    [SerializeField] private ToastCanvasView toastView;
    [SerializeField] private LocationMapCanvasView locationMapView;
    [SerializeField] private PauseMenuCanvasView pauseMenuView;

    private InteractionSystem interactionSystem;
    private TimeSystem timeSystem;
    private LocationSystem locationSystem;
    private bool mapOpen;

    private void Awake()
    {
        instance = this;
        interactionSystem = GetComponent<InteractionSystem>();
        timeSystem = GetComponent<TimeSystem>();
        locationSystem = GetComponent<LocationSystem>();
    }

    private void OnDestroy()
    {
        if (instance == this) instance = null;
    }

    public static void ShowToast(string message)
    {
        if (instance != null && instance.toastView != null)
            instance.toastView.Show(message);
    }

    /// <summary>Метод для вызова из UnityEvent в инспекторе.</summary>
    public void ShowToastEvent(string message)
    {
        ShowToast(message);
    }


    private void Update()
    {
        if (Keyboard.current == null) return;
        bool controlHeld = Keyboard.current.leftCtrlKey.isPressed || Keyboard.current.rightCtrlKey.isPressed;

        if (controlHeld && (Keyboard.current.nKey.wasPressedThisFrame || Keyboard.current.rKey.wasPressedThisFrame))
        {
            if (GameSession.Instance != null)
            {
                string currentScene = locationSystem != null ? locationSystem.CurrentSceneName : GameSession.DefaultLocation;
                GameSession.Instance.StartNewGame(currentScene);
                ShowToast("Начата новая игра");
            }
            return;
        }

        if (controlHeld && Keyboard.current.sKey.wasPressedThisFrame)
        {
            bool saved = GameSession.Instance != null && GameSession.Instance.SaveGame();
            ShowToast(saved ? "Игра сохранена" : "Не удалось сохранить игру");
            return;
        }

        if (controlHeld && Keyboard.current.lKey.wasPressedThisFrame)
        {
            if (GameSession.Instance == null)
            {
                ShowToast("Система игры не готова");
                return;
            }

            SaveLoadStatus status = GameSession.Instance.LoadGame();
            if (status == SaveLoadStatus.Loaded)
            {
                ShowToast("Сохранение загружено");
                string targetScene = GameSession.Instance.CurrentLocation;
                if (!string.IsNullOrEmpty(targetScene) && SceneManager.GetActiveScene().name != targetScene)
                {
                    SceneManager.LoadScene(targetScene);
                }
            }
            else if (status == SaveLoadStatus.Corrupt)
                ShowToast("Файл сохранения повреждён");
            else
                ShowToast("Сохранение не найдено");

            return;
        }

        if (Keyboard.current.mKey.wasPressedThisFrame)
        {
            ToggleMap(!mapOpen);
        }

        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            // Если открыта карта — сначала закрываем её
            if (locationMapView != null && mapOpen)
            {
                locationMapView.Close();
                return;
            }

            if (pauseMenuView != null)
                pauseMenuView.Toggle();
        }
    }

    private void ToggleMap(bool open)
    {
        mapOpen = open;
        UpdateModalState();

        if (locationMapView == null) return;

        if (mapOpen)
            locationMapView.Open(locationSystem, timeSystem, () => ToggleMap(false));
        else
            locationMapView.Close();
    }

    private void UpdateModalState()
    {
        if (interactionSystem != null) interactionSystem.SetModalLock(mapOpen);
    }
}
