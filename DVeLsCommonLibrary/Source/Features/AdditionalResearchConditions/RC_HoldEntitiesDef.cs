using Verse;

namespace DVeLsCommonLibrary.Features.AdditionalResearchConditions
{
    public class RC_HoldEntitiesDef : ResearchConditionDef
    {
        private int targetAmountRequired = 0;
        private const int currentTargets = 1;
        private PawnKindDef targetPawnKindDef;
        public override bool IsMet() => currentTargets >= targetAmountRequired;
        public override string CurrentStatus() => $"{currentTargets} / {targetAmountRequired}";
    }
}
