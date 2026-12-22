using System.Collections.Generic;
using System.Linq;
using Verse;

namespace DVeLsCommonLibrary.Features.AdditionalResearchConditions
{
    public static class Extensions
    {
        public static List<ResearchConditionDef> AdditionalConditions(this ResearchProjectDef project)
        {
            return project?.GetModExtension<AdditionalResearchConditions.DefExtension>()?.conditions ?? [];
        }

        /// <summary>
        /// null-safe
        /// </summary>
        public static bool AdditionalConditionsMet(this ResearchProjectDef project)
        {
            return project?.GetModExtension<AdditionalResearchConditions.DefExtension>()?.conditions.All(x => x.IsMet()) ?? true;
        }
    }
}
