using System.Linq;
using HarmonyLib;
using Verse;

namespace DVeLsCommonLibrary.Features.AdditionalResearchConditions.HarmonyPatches.ResearchProjectDefPatches
{
    [HarmonyPatchCategory(nameof(DCLFeatureId.AdditionalResearchConditions))]
    [HarmonyPatch(typeof(ResearchProjectDef), nameof(ResearchProjectDef.CanStartNow), MethodType.Getter)]
    public static class CanStartNowPatch
    {
        [HarmonyPostfix]
        public static void AddConditionalResearchCheck(ref bool __result, ResearchProjectDef __instance)
        {
            __result = __result && __instance.AdditionalConditionsMet();
        }
    }
}
