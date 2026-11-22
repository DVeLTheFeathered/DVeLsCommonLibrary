using HarmonyLib;
using RimWorld;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using Verse;

namespace DVeLsCommonLibrary.Features.AdditionalResearchConditions.HarmonyPatches.MainTabWindow_ResearchPatches
{
    [HarmonyPatchCategory(nameof(DCLFeature.AdditionalResearchConditions))]
    [HarmonyPatch(typeof(MainTabWindow_Research), "DrawStartButton")]
    
    public static class DrawStartButtonPatch
    {
        [HarmonyTranspiler]
        public static List<CodeInstruction> AddLockedExplanations(/*ResearchProjectDef ___selectedProject, */IEnumerable<CodeInstruction> instructions, ILGenerator ilGenerator)
        {
            CodeMatcher codeMatcher = new CodeMatcher(instructions, ilGenerator);

            // Vanilla does series of 
            // if (!condition) modify locked reasons
            // We add method call after AnalyzedThingsRequirementsMet:
            // if (!AnalyzedThingsRequirementsMet) stuff
            // ProcessConditions(curResearch, lockedReasons)

            // Search for AnalyzedThingsRequirementsMet branch and retarget it to our new code block
            //IL_01ec: callvirt instance bool Verse.ResearchProjectDef::get_AnalyzedThingsRequirementsMet()
            //IL_01f1: brtrue.s IL_0247
            codeMatcher.MatchEndForward(
                CodeMatch.GetsProperty(() => default(ResearchProjectDef).AnalyzedThingsRequirementsMet),
                CodeMatch.Branches()
            );
            codeMatcher.ThrowIfInvalid($"{nameof(DrawStartButtonPatch)}.{nameof(AddLockedExplanations)} could not find AnalyzedThingsRequirementsMet");
            if (codeMatcher.Instruction.operand is not Label originalLabel) throw new Exception($"{nameof(DrawStartButtonPatch)}.{nameof(AddLockedExplanations)} wrong operand type: label was expected");
            codeMatcher.DefineLabel(out var newBlockStart);
            codeMatcher.Instruction.operand = newBlockStart;

            // Search for original "after AnalyzedThingsRequirementsMet" code and insert method call before it
            codeMatcher.SearchForward(x => x.labels.Contains(originalLabel));
            codeMatcher.ThrowIfInvalid($"{nameof(DrawStartButtonPatch)}.{nameof(AddLockedExplanations)} could not find required label");
            codeMatcher.Insert(
                new CodeInstruction(OpCodes.Ldarg_0).WithLabels(newBlockStart),
                CodeInstruction.LoadField(typeof(MainTabWindow_Research), "selectedProject"),//.WithLabels(newBlockStart),
                //new CodeInstruction(OpCodes.Ldarg_0),
                CodeInstruction.LoadField(typeof(MainTabWindow_Research), "lockedReasons"),
                CodeInstruction.Call(typeof(DrawStartButtonPatch), nameof(ProcessConditions))
                //CodeInstruction.Call(()=> ProcessConditions(default, default))
                );
            
            return codeMatcher.Instructions();
        }

        /// <param name="lockedReasons">Original lockedReasons of MainTabWindow_Research</param>
        public static void ProcessConditions(ResearchProjectDef curResearch, List<string> lockedReasons)
        {
            List<ResearchConditionDef> conds = curResearch?.GetModExtension<AdditionalResearchConditionsDefModExtension>()?.conditions ?? [];
            lockedReasons.AddRange(conds.Where(x=>!x.IsMet()).Select(x=>x.LockedMessage()));
        }

    }
}
