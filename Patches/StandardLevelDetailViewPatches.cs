using HarmonyLib;
using RememberJumpDistance.UI;
using System.Collections.Generic;

namespace RememberJumpDistance.Patches;

[HarmonyPatch(typeof(StandardLevelDetailView))]
internal static class StandardLevelDetailViewPatches
{
    [HarmonyPostfix]
    [HarmonyPatch(nameof(StandardLevelDetailView.SetContent), typeof(BeatmapLevel), typeof(BeatmapDifficultyMask), typeof(HashSet<BeatmapCharacteristicSO>), typeof(BeatmapDifficulty), typeof(BeatmapCharacteristicSO), typeof(PlayerData))]
    private static void SetContentPostfix(StandardLevelDetailView __instance)
    {
        RememberJumpDistanceManager.Instance?.RefreshView(__instance);
    }

    [HarmonyPostfix]
    [HarmonyPatch(nameof(StandardLevelDetailView.RefreshContent))]
    private static void RefreshContentPostfix(StandardLevelDetailView __instance)
    {
        RememberJumpDistanceManager.Instance?.RefreshView(__instance);
    }
}
