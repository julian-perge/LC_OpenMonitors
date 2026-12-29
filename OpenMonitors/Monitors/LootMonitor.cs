using System.Collections.Generic;
using System.Linq;
using System.Text;
using TMPro;
using UnityEngine;
using static OpenMonitors.Plugin;

namespace OpenMonitors.Monitors;

public class LootMonitor : MonoBehaviour
{
    public static LootMonitor Instance = null!;

    public TextMeshProUGUI textMesh = null!;

    private GameObject _ship = null!;

    public void Start()
    {
        if (!Instance) Instance = this;
        ModLogger.LogDebug($"{name} -> Start()");
        textMesh = GetComponent<TextMeshProUGUI>();
        textMesh.text = "LOOT:\n$NaN";
        _ship = GameObject.Find("/Environment/HangarShip");
        UpdateMonitor();
    }

    public void UpdateMonitor()
    {
        ModLogger.LogDebug($"{name} -> UpdateMonitor()");
        textMesh.text = Config.HideLoot.Value ? string.Empty : UpdateLootText();
    }

    private string UpdateLootText()
    {
        ModLogger.LogDebug($"{name} -> CalculateInShip()");
        var lootBuilder = new StringBuilder("LOOT:").AppendLine();
        var scrapItems = _ship
            .GetComponentsInChildren<GrabbableObject>()
            .Where(x => x.itemProperties.isScrap);
        
        int valueInShip = GetScrapValueInShip(scrapItems);
        ModLogger.LogDebug($"--> Scrap in ship: {valueInShip}");
        
        lootBuilder.AppendLine(valueInShip.ToString());
        if (!Config.HideOutsideLoot.Value)
        {
            int valueOutsideShip = GetScrapValueOutsideShip(FindObjectsOfType<GrabbableObject>().Where(x => x.itemProperties.isScrap));
            ModLogger.LogDebug($"--> Scrap outside ship: {valueOutsideShip}");
            lootBuilder.AppendLine("OUTSIDE:").Append(valueOutsideShip.ToString());
        }

        return lootBuilder.ToString();
    }

    private static int GetScrapValueInShip(IEnumerable<GrabbableObject> scrap)
    {
        return scrap
            .Where(x => x is {isInShipRoom: true, isPocketed: false, isHeld: false, isInFactory: false })
            .Sum(x => x.scrapValue);
    }

    private static int GetScrapValueOutsideShip(IEnumerable<GrabbableObject> scrap)
    {
        return scrap
            .Where(x => !x.isInShipRoom)
            .Sum(x => x.scrapValue);
    }
}
