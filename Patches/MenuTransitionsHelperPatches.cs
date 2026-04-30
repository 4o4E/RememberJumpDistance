using HarmonyLib;
using RememberJumpDistance.UI;
using System.Collections.Generic;
using System.Reflection;

namespace RememberJumpDistance.Patches;

[HarmonyPatch]
internal static class MenuTransitionsHelperPatches
{
    private static IEnumerable<MethodBase> TargetMethods()
    {
        foreach (MethodInfo method in typeof(MenuTransitionsHelper).GetMethods(BindingFlags.Instance | BindingFlags.Public))
        {
            if (method.Name == nameof(MenuTransitionsHelper.StartStandardLevel))
            {
                yield return method;
            }
        }
    }

    private static void Prefix(ref BeatmapKey beatmapKey, ref PlayerSpecificSettings playerSpecificSettings)
    {
        RememberJumpDistanceManager.Instance?.ApplyConfiguredOffsetForGameplay(beatmapKey, ref playerSpecificSettings);
    }
}
