using System.Collections.Generic;
using Verse;

namespace DVeLsCommonLibrary.Features.AdditionalResearchConditions
{
    public class ResearchConditionDef : Def
    {
        private string lockedMessage = null;
        public virtual bool IsMet() => true;
        public virtual string CurrentStatus() => IsMet().ToString();
        public virtual string LockedMessage() => lockedMessage ??= "DefaultResearchLockedMessage".Translate();

        public virtual string Description() => description ??= $"{defName}";
        
        public override IEnumerable<string> ConfigErrors()
        {
            foreach (var s in base.ConfigErrors()) yield return s;
            if (description is null) yield return "Research condition missing description";
        }
    }
}
