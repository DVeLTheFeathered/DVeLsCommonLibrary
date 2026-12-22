using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using UnityEngine;
using Verse;

namespace DVeLsCommonLibrary.Features.AdditionalResearchConditions.Compatibility.ResearchReinvented.HarmonyPatches.MainTabWindow_ResearchReinventedPatches
{
    [HarmonyPatchCategory("Compatibility_AdditionalResearchConditions_ResearchReinvented")]
    [HarmonyPatch("MainTabWindow_ResearchReinvented", "DoUnavailabilityLabel")]
    public static class DoUnavailabilityLabelPatch
    {
        private static Color Unavailable_Blocked;
        private static int _enum_ResearchPrerequisitesNotMet;

        [HarmonyPrepare]
        public static bool Prepare()
        {
            Unavailable_Blocked = AccessTools.StaticFieldRefAccess<Color>(
                AccessTools.TypeByName("PeteTimesSix.ResearchReinvented.Rimworld.UI.MainTabWindow_ResearchReinvented") ?? throw new NullReferenceException($"{nameof(DoUnavailabilityLabelPatch)}. Could not find type MainTabWindow_ResearchReinvented")
                , "UNAVAILABLE_BLOCKED");
            _enum_ResearchPrerequisitesNotMet = Convert.ToInt32(Enum.Parse(
                    AccessTools.TypeByName("PeteTimesSix.ResearchReinvented.Opportunities.OpportunityAvailability") ?? throw new NullReferenceException($"{nameof(DoUnavailabilityLabelPatch)}. Could not find enum OpportunityAvailability"),
                    "ResearchPrerequisitesNotMet"));
            return true;
        }

        [HarmonyTranspiler]
        public static List<CodeInstruction> UnavailablePrerequisitesNotMet(IEnumerable<CodeInstruction> instructions, ILGenerator ilGenerator)
        {
            CodeMatcher codeMatcher = new CodeMatcher(instructions, ilGenerator);

            // All values are processed in switch()
            // {
            // case OpportunityAvailability.CategoryFinished:
            //     GUI.color = UNAVAILABLE_FINISHED;
            //     reason = compact ? RR_OpportunityBlocked_CategoryFinished_short : RR_OpportunityBlocked_CategoryFinished;
            //     break;
            // }
            // So we will add one special case right before these values are used for drawing label
            MethodInfo method_LabelFitHeightAware = AccessTools.Method(
                AccessTools.TypeByName("PeteTimesSix.ResearchReinvented.Rimworld.UI.Widgets_Extra") ?? throw new NullReferenceException($"{nameof(DoUnavailabilityLabelPatch)}. Could not find type Widgets_Extra"),
                "LabelFitHeightAware") ?? throw new NullReferenceException($"{nameof(DoUnavailabilityLabelPatch)}.{nameof(UnavailablePrerequisitesNotMet)}. Could not find method Widgets_Extra.LabelFitHeightAware in ResearchReinvented");
            codeMatcher.MatchStartForward(
                CodeMatch.LoadsArgument(),
                CodeMatch.LoadsLocal(),
                CodeMatch.LoadsConstant(),
                CodeMatch.Calls(method_LabelFitHeightAware)
            );
            codeMatcher.ThrowIfInvalid($"{nameof(DoUnavailabilityLabelPatch)}.{nameof(UnavailablePrerequisitesNotMet)} could not find call to LabelFitHeightAware");
            
            codeMatcher.Insert(
                CodeInstruction.LoadArgument(0), // availability
                CodeInstruction.LoadArgument(2), // compact
                CodeInstruction.LoadLocal(0, true), // reason
                CodeInstruction.Call(typeof(DoUnavailabilityLabelPatch), nameof(ProcessPrerequisitesNotMet))
            );
            
            return codeMatcher.Instructions();
        }

        private static string _reason = "ResearchReinventedLockedReasonPrerequisitesNotMet".Translate();
        private static string _reason_c = "ResearchReinventedLockedReasonPrerequisitesNotMet_compact".Translate();
        private static void ProcessPrerequisitesNotMet(int availability, bool compact, ref string reason)
        {
            if (availability != _enum_ResearchPrerequisitesNotMet) return;
            GUI.color = Unavailable_Blocked;
            reason = compact 
                ? _reason_c
                : _reason;
        }
    }
}
