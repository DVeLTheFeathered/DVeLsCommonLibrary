using System.Linq;
using HarmonyLib;
using Verse;

namespace DVeLsCommonLibrary.Features.AdditionalResearchConditions.HarmonyPatches.ResearchProjectDefPatches
{
    [HarmonyPatchCategory(nameof(DCLFeature.AdditionalResearchConditions))]
    [HarmonyPatch(typeof(ResearchProjectDef), nameof(ResearchProjectDef.CanStartNow), MethodType.Getter)]
    public static class CanStartNowPatch
    {
        [HarmonyPostfix]
        public static void AddConditionalResearchCheck(ref bool __result, ResearchProjectDef __instance)
        {
            var arc = __instance.GetModExtension<AdditionalResearchConditionsDefModExtension>();
            if (arc is null) return;
            __result = __result && arc.conditions.All(cond => cond.IsMet());
        }
    }
}
