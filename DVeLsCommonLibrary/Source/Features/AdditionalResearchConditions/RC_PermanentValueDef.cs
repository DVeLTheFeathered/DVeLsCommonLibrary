using Verse;

namespace DVeLsCommonLibrary.Features.AdditionalResearchConditions
{
    public class RC_PermanentValueDef : ResearchConditionDef
    {
        private bool value;
        public override bool IsMet() => value;
    }
}
