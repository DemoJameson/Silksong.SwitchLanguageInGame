using System.Diagnostics;
using HarmonyLib;
using TeamCherry.Localization;
using TMProOld;

namespace Silksong.SwitchLanguageInGame.Components;

public class DebugComponent : PluginComponent {
#if DEBUG
    [HarmonyPatch]
    private static class Patches {
        [HarmonyPatch(typeof(Language), nameof(Language.Get), typeof(string), typeof(string))]
        [HarmonyPostfix]
        private static void LanguageGet(string key, string sheetTitle, string __result) {
            Logger.LogWarning($"Language.Get({key}, {sheetTitle}) = {__result}");
            Logger.LogInfo(new StackTrace());
        }

        [HarmonyPatch(typeof(TMP_Text), nameof(TMP_Text.text), MethodType.Setter)]
        [HarmonyPostfix]
        private static void TMP_TextSetText(string value) {
            Logger.LogWarning($"TMP_Text.set_text({value})");
            Logger.LogInfo(new StackTrace());
        }

        [HarmonyPatch(typeof(LocalisedString), nameof(LocalisedString.ToString), typeof(bool))]
        [HarmonyPostfix]
        private static void LocalisedStringToString(LocalisedString __instance, bool allowBlankText, string __result) {
            LogLocalisedString(__instance, allowBlankText, __result);
        }
    }

    private static void LogLocalisedString(LocalisedString instance, bool allowBlankText, string result) {
        Logger.LogWarning($"LocalisedString.ToString(sheet: {instance.Sheet}, key: {instance.Key}, allowBlankText: {allowBlankText}) = {result}");
        Logger.LogInfo(new StackTrace());
    }
#endif
}