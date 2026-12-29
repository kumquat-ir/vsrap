using HarmonyLib;
using UnityEngine;

namespace vsrap;

[HarmonyPatch]
public class TitleScreenInfo {
    public static string versionInfoString => "VSR Archipelago " + MyPluginInfo.PLUGIN_VERSION;
    private static GlyphBox versionInfoBox;

    [HarmonyPatch(typeof(TitleScreen), "Awake")]
    [HarmonyPostfix]
    static void initVersionInfo(TitleScreen __instance) {
        Transform gameVersionTransform = __instance.transform.Find("DateBox");
        versionInfoBox = UIUtil.createGlyphBox(versionInfoString, "ArchipelagoVersion", __instance, gameVersionTransform.gameObject);
        versionInfoBox.alignment = GlyphBox.Alignment.RIGHT;
        versionInfoBox.makeAllCharsVisible();
        GameObject versionInfoGameObject = GameObject.Find("ArchipelagoVersion");
        versionInfoGameObject.transform.localScale = new Vector3(1, 1, 0);
        RectTransform versionInfoRect = versionInfoGameObject.GetComponent<RectTransform>();
        versionInfoRect.anchorMax = new Vector2(0.5f, 1);
        versionInfoRect.anchorMin = new Vector2(0.5f, 1);
        versionInfoGameObject.transform.localPosition += new Vector3(-5, 22.5f, 0);
    }
}
