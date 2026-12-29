using TMPro;
using UnityEngine;
using static OpenMonitors.Plugin;

namespace OpenMonitors.Monitors;

public class DayMonitor : MonoBehaviour
{
    public static DayMonitor Instance = null!;

    public TextMeshProUGUI textMesh = null!;

    public void Start()
    {
        if (!Instance) Instance = this;
        ModLogger.LogDebug($"{name} -> Start()");
        textMesh = GetComponent<TextMeshProUGUI>();
        textMesh.text = Config.HideDay.Value ? string.Empty : "DAY:\n?";
        ModLogger.LogDebug(
            StartOfRound.Instance.IsHost ? $"{name} -> Start() -> IsHost" : $"{name} -> Start() -> NOT IsHost"
        );
    }

    public void UpdateMonitor()
    {
        ModLogger.LogDebug($"{name} -> UpdateMonitor()");
        textMesh.text = Config.HideDay.Value ? string.Empty : $"DAY:\n{StartOfRound.Instance.gameStats.daysSpent}";
    }
}
