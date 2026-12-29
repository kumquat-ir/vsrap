using HarmonyLib;
using UnityEngine;
using System;

namespace vsrap;

public class UIUtil {
    public static GlyphBox createGlyphBox(string text, string gameObjectName, MonoBehaviour layerParent, GameObject transformParent,
                                          int width = 0, int height = 0, Action<GameObject> preGlyph = null) {
        // begin the magical incantation of "make GlyphBox work without inspector-set fields"
        if (width == 0) {
            width = text.Length + 1; // the text -> lines function is slightly buggy if the text has no spaces and length == width, so we need to +1 here
        }
        if (height == 0) {
            height = Mathf.Min(text.Split('\n').Length, 1);
        }
        UIUtilPatches.nextGlyphBoxSize = (width, height);
        GameObject glyphBoxObject = new GameObject(gameObjectName, typeof(RectTransform));
        glyphBoxObject.layer = layerParent.gameObject.layer;
        if (preGlyph != null) {
            preGlyph.Invoke(glyphBoxObject);
        }
        glyphBoxObject.AddComponent<GlyphBox>();
        glyphBoxObject.transform.SetParent(transformParent.transform, false);
        glyphBoxObject.transform.localScale = new Vector3(2f, 2f, 1f);
        GlyphBox glyphBox = glyphBoxObject.GetComponent<GlyphBox>();
        glyphBox.alignment = GlyphBox.Alignment.CENTER;
        glyphBox.setColor(PauseScreen.DEFAULT_COLOR);
        glyphBox.setPlainText(text);
        glyphBox.makeAllCharsInvisible();
        return glyphBox;
    }
}

[HarmonyPatch]
public class UIUtilPatches {
    private static int glyphsID;
    public static (int, int)? nextGlyphBoxSize = null;

    [HarmonyPatch(typeof(TitleScreen), "Awake")]
    [HarmonyPrefix]
    static void awake(FileSelectScreen __instance) {
        glyphsID = GameObject.Find("GlyphBox").GetInstanceID();
    }

    [HarmonyPatch(typeof(GlyphBox), "Awake")]
    [HarmonyPrefix]
    static void ensureGlyphs(GlyphBox __instance) {
        if (__instance.glyphGameObjects == null) {
            __instance.glyphGameObjects = ((GameObject) Resources.InstanceIDToObject(glyphsID)).GetComponent<GlyphBox>().glyphGameObjects;
        }
        if (__instance.defaultStyle == null) {
            __instance.defaultStyle = new();
        }
        if (nextGlyphBoxSize.HasValue) {
            __instance.width = nextGlyphBoxSize.Value.Item1;
            __instance.height = nextGlyphBoxSize.Value.Item2;
            nextGlyphBoxSize = null;
        }
    }

}
