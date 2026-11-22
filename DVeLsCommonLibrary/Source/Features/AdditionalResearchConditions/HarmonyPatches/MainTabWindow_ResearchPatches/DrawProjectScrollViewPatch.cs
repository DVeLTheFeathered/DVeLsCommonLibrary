using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace DVeLsCommonLibrary.Features.AdditionalResearchConditions.HarmonyPatches.MainTabWindow_ResearchPatches
{
    [HarmonyPatchCategory(nameof(DCLFeature.AdditionalResearchConditions))]
    [HarmonyPatch(typeof(MainTabWindow_Research), "DrawProjectScrollView")]
    public static class DrawProjectScrollViewPatch
    {
        [HarmonyTranspiler]
        public static IEnumerable<CodeInstruction> AddAdditionalConditionsToView(IEnumerable<CodeInstruction> instructions, ILGenerator ilGenerator)
        {
            CodeMatcher codeMatcher = new CodeMatcher(instructions, ilGenerator);

            // Originally, tried to use LocalBuilders for viewRect and y
            // But they usually use OpCodes.Stloc_1 and similar instead of their index as parameter.
            // So, if method will be changed by Ludeon to the extent that their indexes change - will have to rewrite this anyway.
            // For now, sadly, hardcoded them
            const int viewRectIndex = 0;
            const int yIndex = 1;

            // We will copy the behaviour of "create rect then increment y" from the original code:
            //Rect rect3 = new Rect(0.0f, y, viewRect.width, 500f);
            //y += this.DrawStudyRequirements(this.selectedProject, rect3);
            //Rect rect4 = new Rect(0.0f, y, viewRect.width, 500f);
            //y += this.DrawInspectionRequirements(this.selectedProject, rect4);

            //IL_01ed: ldloc.1      // y
            //IL_01ee: ldarg.0      // this
            //IL_01ef: ldarg.0      // this
            //IL_01f0: ldfld        class Verse.ResearchProjectDef RimWorld.MainTabWindow_Research::selectedProject
            //IL_01f5: ldloc.s rect4
            //IL_01f7: call instance float32 RimWorld.MainTabWindow_Research::DrawInspectionRequirements(class Verse.ResearchProjectDef, valuetype[UnityStubs] UnityEngine.Rect)
            //IL_01fc: add
            //IL_01fd: stloc.1      // y <-- We will be here
            MethodInfo drawInspectionRequirementsMethodInfo = typeof(MainTabWindow_Research).Method("DrawInspectionRequirements");
            codeMatcher.MatchEndForward(
                CodeMatch.Calls(drawInspectionRequirementsMethodInfo)
                );
            codeMatcher.ThrowIfInvalid($"{nameof(DrawProjectScrollViewPatch)}.{nameof(AddAdditionalConditionsToView)} could not find call to DrawInspectionRequirements()");
            codeMatcher.Advance(2);

            // Create our drawing rectangle
            LocalBuilder rect;
            codeMatcher.DeclareLocal(typeof(Rect), out rect);
            var rectCtor = AccessTools.Constructor(
                typeof(UnityEngine.Rect),
                new[] { typeof(float), typeof(float), typeof(float), typeof(float) }
            );
            codeMatcher.InsertAfterAndAdvance(
                // rect
                CodeInstruction.LoadLocal(rect.LocalIndex, true),
                new CodeInstruction(OpCodes.Ldc_R4, 0f),
                CodeInstruction.LoadLocal(yIndex),
                CodeInstruction.LoadLocal(viewRectIndex, true),
                CodeInstruction.Call(typeof(Rect), "get_width"),
                new CodeInstruction(OpCodes.Ldc_R4, 500f),
                new CodeInstruction(OpCodes.Call, rectCtor)
            );

            // Call DrawAdditionalConditions method and increment y by the result
            codeMatcher.InsertAfterAndAdvance(
                CodeInstruction.LoadLocal(yIndex),
                new CodeInstruction(OpCodes.Ldarg_0),
                CodeInstruction.LoadField(typeof(MainTabWindow_Research), "selectedProject"),
                CodeInstruction.LoadLocal(rect.LocalIndex),
                CodeInstruction.Call(()=> DrawAdditionalConditions(default, default)),
                new CodeInstruction(OpCodes.Add),
                CodeInstruction.StoreLocal(yIndex)
            );
            
            // Now result looks like 
            //Rect rect4 = new Rect(0.0f, y, viewRect.width, 500f);
            //y += this.DrawInspectionRequirements(this.selectedProject, rect4);
            //Rect newRect = new Rect(0.0f, y, viewRect.width, 500f);
            //y += this.DrawAdditionalConditions(this.selectedProject, rect4);

            return codeMatcher.Instructions();
        }

        private static string header;
        /// <returns>Returns height in pixels of the custom drawing</returns>
        private static float DrawAdditionalConditions(ResearchProjectDef project, Rect rect)
        {
            var arc = project?.GetModExtension<AdditionalResearchConditionsDefModExtension>();
            if (arc is null) return 0;

            float height = 0;
            header ??= "ResearchConditionsHeader".Translate();
            // Widgets.LabelCacheHeight() assigns new value to rect.height
            Widgets.LabelCacheHeight(ref rect, header);
            height += rect.height;
            const int indent = 6;
            rect = new Rect(rect.x + indent, rect.y + rect.height, rect.width - indent,  rect.height);
            // This color stuff... Not my choice, that's how vanilla handles it.
            // Colors from different sources, changing GUI on the fly, TaggedString.Colorize() not working. And all of it is private, so I can't reuse it...
            Color color = GUI.color;
            foreach (var condition in arc.conditions)
            {
                string s = condition.Description() + ": " + condition.CurrentStatus();
                rect.height = Text.CalcHeight(s, rect.width);
                GUI.color = condition.IsMet() ? Color.green : ColorLibrary.RedReadable;
                Widgets.Label(rect, s);
                height += rect.height;
                rect.yMin += rect.height;
            }
            GUI.color = color;
            return height;
        }
    }
}
