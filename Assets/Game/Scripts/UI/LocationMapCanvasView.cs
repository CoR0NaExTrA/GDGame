using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LocationMapCanvasView : MonoBehaviour
{
    [SerializeField] private Transform buttonsContainer;
    [SerializeField] private Button buttonPrefab;

    public void Open(LocationSystem location, TimeSystem time, System.Action onCloseRequested)
    {
        if (location == null) return;

        gameObject.SetActive(true);
        RebuildButtons(location, time, onCloseRequested);
    }

    public void Close()
    {
        gameObject.SetActive(false);
    }

    private void RebuildButtons(LocationSystem location, TimeSystem time, System.Action onCloseRequested)
    {
        foreach (Transform child in buttonsContainer)
            Destroy(child.gameObject);

        IList<LocationSystem.LocationOption> options = location.Locations;
        for (int i = 0; i < options.Count; i++)
        {
            LocationSystem.LocationOption option = options[i];
            Button btn = Instantiate(buttonPrefab, buttonsContainer);

            TMP_Text label = btn.GetComponentInChildren<TMP_Text>();
            if (label != null)
                label.text = option.displayName;

            string targetScene = option.sceneName;
            btn.onClick.AddListener(() =>
            {
                onCloseRequested?.Invoke();
                location.TravelTo(targetScene, time);
            });
        }
    }
}
