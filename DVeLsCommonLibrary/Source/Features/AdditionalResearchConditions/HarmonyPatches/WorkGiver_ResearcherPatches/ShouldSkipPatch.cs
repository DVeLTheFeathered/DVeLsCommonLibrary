using HarmonyLib;
using RimWorld;
using Verse;

namespace DVeLsCommonLibrary.Features.AdditionalResearchConditions.HarmonyPatches.WorkGiver_ResearcherPatches
{
    [HarmonyPatchCategory(nameof(DCLFeatureId.AdditionalResearchConditions))]
    [HarmonyPatch(typeof(WorkGiver_Researcher), nameof(WorkGiver_Researcher.ShouldSkip))]
    public static class ShouldSkipPatch
    {
        [HarmonyPostfix]
        public static void SkipIfConditionsNotMet(ref bool __result)
        {
            __result = __result || !Find.ResearchManager.GetProject().AdditionalConditionsMet();
        }
    }
}
