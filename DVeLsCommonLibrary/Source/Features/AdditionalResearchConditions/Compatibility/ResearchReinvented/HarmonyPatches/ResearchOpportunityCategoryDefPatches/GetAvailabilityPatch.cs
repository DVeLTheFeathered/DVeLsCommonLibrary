using HarmonyLib;
using System;
using Verse;
using static UnityEngine.Networking.UnityWebRequest;

namespace DVeLsCommonLibrary.Features.AdditionalResearchConditions.Compatibility.ResearchReinvented.HarmonyPatches.ResearchOpportunityCategoryDefPatches
{
    [HarmonyPatchCategory("Compatibility_AdditionalResearchConditions_ResearchReinvented")]
    [HarmonyPatch("ResearchOpportunityCategoryDef", "GetAvailability")]
    public static class GetAvailabilityPatch
    {
        // Technically, __result should be OpportunityAvailability.
        // But I do not want to reference whole project for one enum, so will use roundabout way of getting it...
        [HarmonyPostfix]
        public static void CheckAdditionalConditions(ref object __result, ResearchProjectDef project)
        {
            if (project.AdditionalConditionsMet()) return;
            __result = Enum.Parse(__result.GetType(), "ResearchPrerequisitesNotMet");
        }
    }
}
