using RimWorld;
using System;
using System.Collections.Generic;
using System.Linq;
using DVeLsCommonLibrary.Internal;
using Verse;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace DVeLsCommonLibrary.Features.AdditionalResearchConditions
{
    public class Alert_ResearchConditions : Alert_DCL
    {
        public Alert_ResearchConditions()
        {
            defaultLabel = "AlertResearchConditionsNotMetLabel".Translate();
            defaultExplanation = "AlertResearchConditionsNotMetExplanation".Translate();
        }

        public override AlertReport GetReport()
        {
            List<ResearchProjectDef> activeProjects = new List<ResearchProjectDef>();
            ResearchManager researchManager = Find.ResearchManager;
            ResearchProjectDef proj = researchManager.GetProject();
            if (proj is not null) activeProjects.Add(proj);

            foreach (KnowledgeCategoryDef cat in DefDatabase<KnowledgeCategoryDef>.AllDefs) {
                proj = researchManager.GetProject(cat);
                if (proj is not null) activeProjects.Add(proj);
            }
            
            return activeProjects.Any(x => !x.AdditionalConditionsMet());
        }

        protected override void OnClick()
        {
            Find.MainTabsRoot.SetCurrentTab(MainButtonDefOf.Research);
            ((MainTabWindow_Research)MainButtonDefOf.Research.TabWindow).CurTab = ResearchTabDefOf.Main;
        }

        //public override string GetLabel()
        //{
        //    return "";
        //}

        //public override TaggedString GetExplanation()
        //{
        //    return "";
        //}
    }
}
