using DVeLsCommonLibrary.Features.AdditionalResearchConditions.HarmonyPatches.MainTabWindow_ResearchPatches;
using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using RimWorld;
using Verse;

namespace DVeLsCommonLibrary.Features.AdditionalResearchConditions.HarmonyPatches.ResearchProjectDefPatches
{
    [HarmonyPatchCategory(nameof(DCLFeatureId.AdditionalResearchConditions))]
    [HarmonyPatch(typeof(ResearchProjectDef), nameof(ResearchProjectDef.GetTip))]
    public static class GetTipPatch
    {
        [HarmonyTranspiler]
        public static List<CodeInstruction> ExpandTooltip(IEnumerable<CodeInstruction> instructions, ILGenerator ilGenerator)
        {
            CodeMatcher codeMatcher = new CodeMatcher(instructions, ilGenerator);

            // Vanilla does series of 
            // if (!condition) add string
            // We add method call after (this.RequiredAnalyzedThingCount > 0) block
            // if (this.RequiredAnalyzedThingCount > 0) stuff;
            // AdditionalConditionsTooltip(this, ref cachedDescription);

            // Search for RequiredAnalyzedThingCount branch and retarget it to our new code block
            //IL_00d6: call instance int32 Verse.ResearchProjectDef::get_RequiredAnalyzedThingCount()
            //IL_00db: ldc.i4.0
            //IL_00dc: ble.s IL_015c
            codeMatcher.MatchEndForward(
                CodeMatch.GetsProperty(() => default(ResearchProjectDef).RequiredAnalyzedThingCount),
                new CodeMatch(OpCodes.Ldc_I4_0),
                CodeMatch.Branches()
            );
            codeMatcher.ThrowIfInvalid($"{nameof(GetTipPatch)}.{nameof(ExpandTooltip)} could not find RequiredAnalyzedThingCount");
            if (codeMatcher.Instruction.operand is not Label originalLabel) throw new Exception($"{nameof(GetTipPatch)}.{nameof(ExpandTooltip)}. Wrong operand type: label was expected");
            codeMatcher.DefineLabel(out var newBlockStart);
            codeMatcher.Instruction.operand = newBlockStart;

            // Search for original "after RequiredAnalyzedThingCount check" code and insert method call before it
            codeMatcher.SearchForward(x => x.labels.Contains(originalLabel));
            codeMatcher.ThrowIfInvalid($"{nameof(GetTipPatch)}.{nameof(ExpandTooltip)} could not find required label");
            codeMatcher.Insert(
                new CodeInstruction(OpCodes.Ldarg_0).WithLabels(newBlockStart),
                //CodeInstruction.LoadField(typeof(MainTabWindow_Research), "selectedProject"),//.WithLabels(newBlockStart),
                new CodeInstruction(OpCodes.Ldarg_0),
                CodeInstruction.LoadField(typeof(ResearchProjectDef), "cachedDescription", true),
                CodeInstruction.Call(typeof(GetTipPatch), nameof(AdditionalConditionsTooltip))
                //CodeInstruction.Call(()=> ProcessConditions(default, default))
            );

            return codeMatcher.Instructions();
        }

        private static void AdditionalConditionsTooltip(ResearchProjectDef project, ref string cachedDescription)
        {
            var conds = project?.GetModExtension<AdditionalResearchConditions.DefExtension>()?.conditions ?? [];
            if (!conds.Any()) return;
            string str = "ResearchConditionsHeader".Translate() + ":" + "\r\n";
            foreach (var cond in conds) {
                str += $"  {cond.Description()}\r\n";
            }
            str = str.TrimEnd('\r', '\n');
            cachedDescription = $"{cachedDescription}\r\n\r\n{str}";
        }
    }
}
