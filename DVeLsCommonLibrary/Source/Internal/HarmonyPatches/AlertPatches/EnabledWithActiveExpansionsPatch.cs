using HarmonyLib;
using RimWorld;

namespace DVeLsCommonLibrary.Internal.HarmonyPatches.AlertPatches
{
    [HarmonyPatchCategory("Internal")]
    [HarmonyPatch(typeof(Alert), nameof(Alert.EnabledWithActiveExpansions), MethodType.Getter)]
    public static class EnabledWithActiveExpansionsPatch
    {
        [HarmonyPostfix]
        public static void EnabledByFeature(ref bool __result, Alert __instance)
        {
            __result = __result && (__instance is not Alert_DCL || DCLFeatureManager.AlertIsRequired(__instance));
        }
    }
}
