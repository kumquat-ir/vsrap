using HarmonyLib;
using UnityEngine;
using UnityEngine.UI;

namespace vsrap;

[HarmonyPatch]
public class Map {
    private static Sprite itemSprite = null;
    private static Sprite foundItemSprite = null;

    private static Sprite makeSprite(Color32 b, Color32 c) {
        Texture2D tex = new Texture2D(9, 6);
        Color32 e = Color.clear;
        Color32[] pixels = [
            e, e, e, e, e, e, e, e, e,
            e, e, e, e, b, b, e, e, e,
            e, e, e, b, c, c, b, e, e,
            e, e, e, b, c, c, b, e, e,
            e, e, e, e, b, b, e, e, e,
            e, e, e, e, e, e, e, e, e,
        ];
        tex.SetPixels32(pixels);
        tex.filterMode = FilterMode.Point;
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.Apply();

        return Sprite.Create(tex, new Rect(0, 0, 9, 6), new Vector2(0.5f, 0.5f));
    }

    private static Sprite getReachableItemSprite() {
        if (itemSprite == null) {
            itemSprite = makeSprite(new Color32(192, 0, 190, 255), new Color32(218, 36, 26, 255));
        }

        return itemSprite;
    }

    private static Sprite getUnreachableFoundItemSprite() {
        if (foundItemSprite == null) {
            foundItemSprite = makeSprite(new Color32(191, 191, 191, 255), new Color32(217, 217, 217, 255));
        }

        return foundItemSprite;
    }

    [HarmonyPatch(typeof(MapUI), "Awake")]
    [HarmonyPostfix]
    public static void mapInit() {
        MapUI.instance.iconDecryptorGameObject.GetComponent<Image>().sprite = getUnreachableFoundItemSprite();
        MapUI.instance.iconDecryptorGameObject.GetComponent<MapIcon>().foundSprite = getReachableItemSprite();
        MapUI.instance.iconDecryptorGameObject.GetComponent<MapIcon>().canBeFound = true;
    }

    [HarmonyPatch(typeof(MapUI), nameof(MapUI.updateIconsFound))]
    [HarmonyPostfix]
    public static void mapUpdate() {
        foreach ((int, int) location in MapData.allLocations()) {
            if (MapUI.instance.iconInPosition(MapUI.Icon.DECRYPTOR, location.Item1, location.Item2)) {
                MapUI.instance.removeIcon(MapUI.Icon.DECRYPTOR, location.Item1, location.Item2);
            }

            if (!VSRAP.enableMapTracker.Value || MapData.locationCompleted(location)) {
                continue;
            }

            MapUI.instance.addIcon(MapUI.Icon.DECRYPTOR, location.Item1, location.Item2, MapData.locationReachable(location));
        }
    }
}
