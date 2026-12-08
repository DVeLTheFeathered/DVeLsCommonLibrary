using System.Collections.Generic;
using Verse;

namespace DVeLsCommonLibrary.Features.AdditionalResearchConditions
{
    public abstract class ResearchConditionDef : Def
    {
        protected string lockedMessage = null;
        public abstract bool IsMet();
        public virtual string CurrentStatus() => IsMet().ToString();
        public virtual string LockedMessage() => lockedMessage ??= "DefaultResearchLockedMessage".Translate();
        public virtual string Description() => description ??= $"{defName}";
        public override IEnumerable<string> ConfigErrors()
        {
            foreach (var s in base.ConfigErrors()) yield return s;
            if (description.NullOrEmpty()) yield return $"Research condition {defName} is missing description";
        }


    }
}
