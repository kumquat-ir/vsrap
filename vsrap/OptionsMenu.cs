using HarmonyLib;
using UnityEngine;
using UnityEngine.UI;
using System.Reflection.Emit;
using System.Collections.Generic;

namespace vsrap;

public class OptionsMenu {
    private static GlyphBox apOptionsText;
    private static GlyphBox apOptionsHeader;
    private static GlyphBox mapTrackerText;
    public static GlyphBox apBackText;

    public static void initTextBoxes(OptionsPage optionsPage) {
        GlyphBox quitBox = optionsPage.transform.Find("QuitText").GetComponent<GlyphBox>();
        apOptionsText = optionsGlyphBox("AP Settings", "APOptionsText", optionsPage, quitBox);
        quitBox.rectTransform.localPosition += new Vector3(0, -40, 0);

        apOptionsHeader = optionsGlyphBox("AP Settings", "APOptionsHeader", optionsPage, quitBox);
        mapTrackerText = optionsGlyphBox("Map Tracker: ???", "MapTrackerText", optionsPage, quitBox);
        apBackText = optionsGlyphBox("Back", "APBackText", optionsPage, quitBox);
    }

    public static void showOptions(List<GlyphBox> options) {
        apOptionsText.makeAllCharsVisible();
        options.Insert(options.Count - 1, apOptionsText);
        options[options.Count - 1].setColor(PauseScreen.DEFAULT_COLOR);

        apOptionsHeader.makeAllCharsInvisible();
        mapTrackerText.makeAllCharsInvisible();
        apBackText.makeAllCharsInvisible();
    }

    public static void hideOptions() {
        apOptionsText.makeAllCharsInvisible();

        apOptionsHeader.makeAllCharsInvisible();
        mapTrackerText.setColor(PauseScreen.DEFAULT_COLOR);
        mapTrackerText.makeAllCharsInvisible();
        apBackText.setColor(PauseScreen.DEFAULT_COLOR);
        apBackText.makeAllCharsInvisible();
    }

    public static bool checkBack() {
        return Keys.instance.backPressed && apBackText.hasVisibleChars;
    }

    public static bool update(OptionsPage optionsPage, List<GlyphBox> options, GlyphBox selected, Image selection, bool titleMode) {
        if (selected == apOptionsText) {
            apOptionsText.setColor(PauseScreen.DEFAULT_COLOR);
            optionsPage.hide();
            selection.enabled = true;
            updateMapTrackerText();
            apOptionsHeader.rectTransform.localPosition = options[0].rectTransform.localPosition;
            mapTrackerText.rectTransform.localPosition = options[1].rectTransform.localPosition;
            apBackText.rectTransform.localPosition = options[2].rectTransform.localPosition;
            options.Clear();
            apOptionsHeader.makeAllCharsVisible();
            mapTrackerText.makeAllCharsVisible();
            apBackText.makeAllCharsVisible();
            options.Add(mapTrackerText);
            options.Add(apBackText);
            OptionsMenuPatches.setSelection(optionsPage, 0, true);
        }
        else if (selected == mapTrackerText) {
            VSRAP.enableMapTracker.Value = !VSRAP.enableMapTracker.Value;
            updateMapTrackerText();
        }
        else if (selected == apBackText) {
            optionsPage.show(titleMode);
            OptionsMenuPatches.setSelection(optionsPage, options.IndexOf(apOptionsText), true);
        }
        else {
            return false;
        }
        return true;
    }

    private static void updateMapTrackerText() {
        mapTrackerText.setPlainText("Map Tracker: " + (VSRAP.enableMapTracker.Value ? "On" : "Off"));
    }

    private static GlyphBox optionsGlyphBox(string initialText, string objectName, OptionsPage optionsPage, GlyphBox refBox) {
        return UIUtil.createGlyphBox(initialText, objectName, optionsPage, optionsPage.gameObject,
                                     preGlyph: (GameObject go) => setupPos(go, refBox.rectTransform));
    }

    private static void setupPos(GameObject box, RectTransform refTransform) {
        RectTransform rt = box.GetComponent<RectTransform>();
        rt.pivot = refTransform.pivot;
        rt.offsetMin = refTransform.offsetMin;
        rt.offsetMax = refTransform.offsetMax;
    }
}

[HarmonyPatch]
public class OptionsMenuPatches {

    [HarmonyPatch(typeof(OptionsPage), "Awake")]
    [HarmonyPostfix]
    static void awake(OptionsPage __instance) {
        OptionsMenu.initTextBoxes(__instance);
    }

    [HarmonyPatch(typeof(OptionsPage), nameof(OptionsPage.show))]
    [HarmonyPostfix]
    static void show(List<GlyphBox> ___options) {
        OptionsMenu.showOptions(___options);
    }

    [HarmonyPatch(typeof(OptionsPage), nameof(OptionsPage.hide))]
    [HarmonyPostfix]
    static void hide() {
        OptionsMenu.hideOptions();
    }

    [HarmonyPatch(typeof(OptionsPage), "setSelection")]
    [HarmonyReversePatch]
    public static void setSelection(OptionsPage instance, int index, bool immediately) {
        throw new System.NotImplementedException("stub method called??");
    }

    [HarmonyPatch(typeof(OptionsPage), nameof(OptionsPage.update))]
    [HarmonyTranspiler]
    static IEnumerable<CodeInstruction> addUpdateHandler(IEnumerable<CodeInstruction> insns, ILGenerator generator) {
        Label backCheck = generator.DefineLabel();
        Label afterBackCheck = generator.DefineLabel();
        Label afterButtonCheck = generator.DefineLabel();

        return new CodeMatcher(insns)
            .MatchForward(false, new CodeMatch(OpCodes.Callvirt, AccessTools.Method(typeof(GlyphBox), "get_" + nameof(GlyphBox.hasVisibleChars))))
            .MatchBack(false, new CodeMatch(OpCodes.Call, AccessTools.Method(typeof(Keys), "get_" + nameof(Keys.instance))))
            .AddLabels([afterBackCheck])
            .Insert(
                new CodeInstruction(OpCodes.Call, AccessTools.Method(typeof(OptionsMenu), nameof(OptionsMenu.checkBack))),
                new CodeInstruction(OpCodes.Brfalse, afterBackCheck),
                new CodeInstruction(OpCodes.Ldc_I4_1),
                new CodeInstruction(OpCodes.Stloc_0),
                new CodeInstruction(OpCodes.Ldsfld, AccessTools.Field(typeof(OptionsMenu), nameof(OptionsMenu.apBackText))),
                new CodeInstruction(OpCodes.Stloc_1)
            ).AddLabels([backCheck])
            .MatchBack(false, new CodeMatch(OpCodes.Call, AccessTools.Method(typeof(OptionsPage), "get_confirmPressed")))
            .Advance(1)
            .SetOperandAndAdvance(backCheck)
            .MatchForward(false, new CodeMatch(OpCodes.Ldfld, AccessTools.Field(typeof(OptionsPage), "resumeText")))
            .Advance(-2)
            .AddLabels([afterButtonCheck])
            .Insert(
                new CodeInstruction(OpCodes.Ldarg_0),
                new CodeInstruction(OpCodes.Ldarg_0),
                new CodeInstruction(OpCodes.Ldfld, AccessTools.Field(typeof(OptionsPage), "options")),
                new CodeInstruction(OpCodes.Ldloc_1),
                new CodeInstruction(OpCodes.Ldarg_0),
                new CodeInstruction(OpCodes.Ldfld, AccessTools.Field(typeof(OptionsPage), "selection")),
                new CodeInstruction(OpCodes.Ldarg_0),
                new CodeInstruction(OpCodes.Ldfld, AccessTools.Field(typeof(OptionsPage), "titleMode")),
                new CodeInstruction(OpCodes.Call, AccessTools.Method(typeof(OptionsMenu), nameof(OptionsMenu.update))),
                new CodeInstruction(OpCodes.Brfalse, afterButtonCheck),
                new CodeInstruction(OpCodes.Ret)
            ).InstructionEnumeration();
    }
}
