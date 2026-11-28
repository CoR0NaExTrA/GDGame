using UnityEngine;

[RequireComponent(typeof(Camera))]
public class CameraAspectFitter : MonoBehaviour
{
    [Header("Эталонное соотношение сторон (16:9)")]
    [SerializeField] private float targetAspectWidth = 16f;
    [SerializeField] private float targetAspectHeight = 9f;

    [Header("Базовый размер камеры для 16:9")]
    [SerializeField] private float baseOrthographicSize = 5f;

    private Camera cam;
    private float lastAspect;

    private void Awake()
    {
        cam = GetComponent<Camera>();
        UpdateCameraSize();
    }

    private void Update()
    {
        // Пересчитываем размер только если окно изменило пропорции
        if (!Mathf.Approximately(cam.aspect, lastAspect))
        {
            UpdateCameraSize();
        }
    }

    private void UpdateCameraSize()
    {
        lastAspect = cam.aspect;
        float targetAspect = targetAspectWidth / targetAspectHeight;

        if (cam.aspect >= targetAspect)
        {
            // Экран шире или равен 16:9 — сохраняем базовую высоту
            cam.orthographicSize = baseOrthographicSize;
        }
        else
        {
            // Экран уже (например, 4:3 или сжатое окно в редакторе) —
            // отдаляем камеру, чтобы края сцены по ширине не обрезались
            cam.orthographicSize = baseOrthographicSize * (targetAspect / cam.aspect);
        }
    }
}
