using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using Verse;
using Verse.AI;

namespace DVeLsCommonLibrary.Features.AdditionalResearchConditions.HarmonyPatches.WorkGiver_DarkStudyInteractPatches
{
    [HarmonyPatchCategory(nameof(DCLFeatureId.AdditionalResearchConditions))]
    [HarmonyPatch(typeof(WorkGiver_DarkStudyInteract), nameof(WorkGiver_DarkStudyInteract.HasJobOnThing))]
    public static class HasJobOnThingPatch
    {
        [HarmonyPostfix]
        public static void ShouldStudyThis(Thing t, ref bool __result)
        {
            if (!__result) return;
            // all nulls are checked in original method, so this is definitely studiable
            CompStudiable comp = (t is Building_HoldingPlatform platform ? platform.HeldPawn : t)?.TryGetComp<CompStudiable>();
            if (comp is null) return;
            KnowledgeCategoryDef thingCat = comp.KnowledgeCategory;
            ResearchProjectDef catProj = Find.ResearchManager.GetProject(thingCat);
            ResearchProjectDef overflowCatProj = Find.ResearchManager.GetProject(thingCat.overflowCategory);
            
            if (catProj?.AdditionalConditionsMet() ?? false) return;
            if (overflowCatProj?.AdditionalConditionsMet() ?? false) return;
            string reason = catProj is null && overflowCatProj is null
                ? "CantStudyNoProject".Translate()
                : "CantStudyConditionsNotMet".Translate();
            JobFailReason.Is(reason);
            __result = false;
        }
    }
}
