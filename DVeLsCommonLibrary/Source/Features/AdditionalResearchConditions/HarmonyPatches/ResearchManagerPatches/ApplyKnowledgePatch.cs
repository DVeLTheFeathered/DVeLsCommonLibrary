using DVeLsCommonLibrary.Features.AdditionalResearchConditions.HarmonyPatches.MainTabWindow_ResearchPatches;
using DVeLsCommonLibrary.Features.AdditionalResearchConditions.HarmonyPatches.ResearchProjectDefPatches;
using HarmonyLib;
using RimWorld;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using Verse;

namespace DVeLsCommonLibrary.Features.AdditionalResearchConditions.HarmonyPatches.ResearchManagerPatches
{
    [HarmonyPatchCategory(nameof(DCLFeatureId.AdditionalResearchConditions))]
    [HarmonyPatch(typeof(ResearchManager), nameof(ResearchManager.ApplyKnowledge), typeof(KnowledgeCategoryDef), typeof(float))]
    public static class ApplyKnowledgePatch
    {
        //[HarmonyPrefix]
        //public static bool ShouldApplyKnowledge(KnowledgeCategoryDef __category)
        //{
        //    // Skip original method if conditions not met
        //    return Find.ResearchManager.GetProject(__category).AdditionalConditionsMet();
        //}

        [HarmonyTranspiler]
        public static IEnumerable<CodeInstruction> CheckAdditionalConditions(IEnumerable<CodeInstruction> instructions, ILGenerator ilGenerator)
        {
            CodeMatcher codeMatcher = new CodeMatcher(instructions, ilGenerator);

            // We must change 
            // if (project != null)
            // to 
            // if (project != null && project.AdditionalConditionsMet())
            // so that all overflow logic stays the same

            // Search for (project != null)
            // IL_0020: ldloc.1      // project
            // IL_0021: brfalse.s    IL_003e
            codeMatcher.MatchStartForward(
                CodeMatch.LoadsLocal(false, "project"),
                CodeMatch.Branches()
            );
            codeMatcher.ThrowIfInvalid($"{nameof(ApplyKnowledgePatch)}.{nameof(CheckAdditionalConditions)} could not find variable \"project\"");
            int projectIndex = codeMatcher.Instruction.LocalIndex(); // at IL_0020: ldloc.1      // project
            codeMatcher.Advance(); // now at IL_0021: brfalse.s    IL_003e
            if (codeMatcher.Instruction.operand is not Label originalLabel) throw new Exception($"{nameof(ApplyKnowledgePatch)}.{nameof(CheckAdditionalConditions)}. Wrong operand type: label was expected");

            // Add ... && project.AdditionalConditionsMet()
            codeMatcher.InsertAfterAndAdvance(
                CodeInstruction.LoadLocal(projectIndex),
                CodeInstruction.Call(typeof(Extensions), nameof(Extensions.AdditionalConditionsMet)),
                new CodeInstruction(OpCodes.Brfalse_S, originalLabel)
            );
            return codeMatcher.Instructions();
        }
    }
}
