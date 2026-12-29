using TMPro;
using UnityEngine;
using static OpenMonitors.Plugin;

namespace OpenMonitors.Monitors;

public class TimeMonitor : MonoBehaviour
{
    public static TimeMonitor Instance = null!;

    public TextMeshProUGUI textMesh = null!;


    public void Start()
    {
        if (!Instance) Instance = this;
        ModLogger.LogDebug($"{name} -> Start()");
        textMesh = GetComponent<TextMeshProUGUI>();
        textMesh.text = Config.HideTime.Value ? string.Empty : "TIME:\n7:30\nAM";
    }

    public void UpdateMonitor()
    {
        // Log.LogDebug($"{name} -> UpdateMonitor()");
        textMesh.text = Config.HideTime.Value ? string.Empty : $"TIME:\n{HUDManager.Instance.clockNumber.text}";
    }
}
