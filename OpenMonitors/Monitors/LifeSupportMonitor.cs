using TMPro;
using UnityEngine;
using static OpenMonitors.Plugin;

namespace OpenMonitors.Monitors;

public class LifeSupportMonitor : MonoBehaviour
{
    public static LifeSupportMonitor Instance = null!;

    private TextMeshProUGUI _textMesh = null!;

    public void Start()
    {
        if (!Instance) Instance = this;
        ModLogger.LogDebug($"{name} -> Start()");
        _textMesh = GetComponent<TextMeshProUGUI>();
    }

    public void UpdateMonitor()
    {
        ModLogger.LogDebug($"{name} -> UpdateMonitor()");
        _textMesh.text = Config.HideLifeSupport.Value
            ? string.Empty
            : $"ALIVE:\n{StartOfRound.Instance.livingPlayers} / {StartOfRound.Instance.connectedPlayersAmount + 1}";
    }
}
