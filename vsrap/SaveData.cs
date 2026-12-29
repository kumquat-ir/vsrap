using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;
using HarmonyLib;
using UnityEngine;

namespace vsrap;

public class APConnectionData {
    public string address = "";
    public int port;
    public string slot = "";
    public string password = "";
}

public class APSaveData {
    public APConnectionData connection = new();
    public HashSet<long> checkedLocations = new();
    public HashSet<long> receivedItems = new();
    public Dictionary<long, int> recievedMultiples = new();
}

[HarmonyPatch]
public class SaveDataPatches {
    private static string sentinel = "-- Archipelago Data v2 --";
    private static string oldSentinel = "-- Archipelago Data --";
    public static string loadError = null;

    [HarmonyPatch(typeof(Vars), "saveDataToString")]
    [HarmonyTranspiler]
    static IEnumerable<CodeInstruction> patchSaveData(IEnumerable<CodeInstruction> insns) {
        return new CodeMatcher(insns)
            .End()
            .MatchBack(false,
                new CodeMatch(OpCodes.Ldloc_0),
                new CodeMatch(OpCodes.Callvirt, AccessTools.Method(typeof(StringBuilder), nameof(StringBuilder.AppendLine), new Type[] { })),
                new CodeMatch(OpCodes.Pop),
                new CodeMatch(OpCodes.Ldloc_0),
                new CodeMatch(OpCodes.Callvirt)
            )
            .Advance(2)
            .InsertAndAdvance(
                new CodeInstruction(OpCodes.Call, AccessTools.Method(typeof(SaveDataPatches), nameof(SaveDataPatches.addSaveData)))
            ).InstructionEnumeration();
    }

    [HarmonyPatch(typeof(Vars), "loadDataFromString")]
    [HarmonyTranspiler]
    static IEnumerable<CodeInstruction> patchLoadData(IEnumerable<CodeInstruction> insns) {
        return new CodeMatcher(insns)
            .End()
            .MatchBack(false, new CodeMatch(OpCodes.Ret))
            .InsertAndAdvance(
                new CodeInstruction(OpCodes.Ldloc_2),
                new CodeInstruction(OpCodes.Call, AccessTools.Method(typeof(SaveDataPatches), nameof(SaveDataPatches.readLoadedData)))
            ).InstructionEnumeration();
    }

    [HarmonyPatch(typeof(Vars), nameof(Vars.goToTitleScreen))]
    [HarmonyPostfix]
    static void patchReturnToTitle() {
        APSession.cleanupSession();
        Notifications.clearQueue();
    }

    [HarmonyPatch(typeof(Vars), "loadDefaultData")]
    [HarmonyPostfix]
    static void patchNewFile() {
        APSaveData save = new();
        save.connection.address = "archipelago.gg";
        save.connection.port = 0;
        save.connection.slot = "Oracle";
        save.connection.password = "";
        APSession.currentSave = save;
    }

    [HarmonyPatch(typeof(Vars), nameof(Vars.loadData))]
    [HarmonyPatch(typeof(Vars), nameof(Vars.saveData))]
    [HarmonyPatch(typeof(Vars), nameof(Vars.deleteData))]
    [HarmonyPatch(typeof(FileSelectScreen), nameof(FileSelectScreen.saveToQuickdata))]
    [HarmonyPatch(typeof(FileSelectScreen), nameof(FileSelectScreen.removeFromQuickdata))]
    [HarmonyPatch(typeof(FileSelectScreen), "createFileSelects")]
    [HarmonyTranspiler]
    static IEnumerable<CodeInstruction> patchSaveLocation(IEnumerable<CodeInstruction> insns) {
        return new CodeMatcher(insns)
            .MatchForward(false, new CodeMatch(OpCodes.Call, AccessTools.Method(typeof(Application), "get_" + nameof(Application.persistentDataPath))))
            .Repeat(match => match.SetOperandAndAdvance(AccessTools.Method(typeof(SaveDataPatches), nameof(SaveDataPatches.apDataPath))))
            .InstructionEnumeration();
    }

    private static string apDataPath() {
        string dir = Application.persistentDataPath + "/archipelago";
        if (!Directory.Exists(dir)) {
            Directory.CreateDirectory(dir);
        }
        return dir;
    }

    private static StringBuilder addSaveData(StringBuilder builder) {
        builder.AppendLine(sentinel);

        APSaveData save = APSession.currentSave;
        APConnectionData conn = save.connection;
        builder.AppendLine(conn.address);
        builder.AppendLine(conn.port.ToString());
        builder.AppendLine(conn.slot);
        builder.AppendLine(conn.password);
        builder.AppendLine(String.Join(",", save.checkedLocations));
        builder.AppendLine(String.Join(",", save.receivedItems));
        builder.AppendLine(String.Join(",", save.recievedMultiples.Select(entry => $"{entry.Key}:{entry.Value}")));

        return builder;
    }

    private static void readLoadedData(string[] data) {
        int baseIndex = 22;
        bool oldData = false;
        if (data.Length >= baseIndex + 4 && data[baseIndex] == oldSentinel) {
            oldData = true;
        }
        else if (data.Length <= baseIndex + 7 || data[baseIndex] != sentinel) {
            loadError = "Cannot load vanilla saves!";
            return;
        }

        APSaveData save = new();

        if (oldData) {
            string[] connectionInfo = data[baseIndex + 1].Split(',');
            save.connection.address = connectionInfo[0];
            save.connection.port = int.Parse(connectionInfo[1]);
            save.connection.slot = connectionInfo[2];
            save.connection.password = connectionInfo[3];
            baseIndex -= 3;
        }
        else {
            save.connection.address = data[baseIndex + 1];
            save.connection.port = int.Parse(data[baseIndex + 2]);
            save.connection.slot = data[baseIndex + 3];
            save.connection.password = data[baseIndex + 4];
        }

        save.checkedLocations = new HashSet<long>(data[baseIndex + 5]
                                                  .Split(',')
                                                  .Where(id => !String.IsNullOrWhiteSpace(id))
                                                  .Select(id => long.Parse(id)));
        save.receivedItems = new HashSet<long>(data[baseIndex + 6]
                                               .Split(',')
                                               .Where(id => !String.IsNullOrWhiteSpace(id))
                                               .Select(id => long.Parse(id)));
        save.recievedMultiples = data[baseIndex + 7]
            .Split(',')
            .Where(id => !String.IsNullOrWhiteSpace(id))
            .Select(str => str.Split(':'))
            .ToDictionary(s => long.Parse(s[0]), s => int.Parse(s[1]));

        APSession.currentSave = save;
    }

    public static bool handleLoadError(FileSelectScreen screen) {
        if (loadError != null) {
            screen.showError(loadError);
            loadError = null;
            return false;
        }

        return true;
    }
}
