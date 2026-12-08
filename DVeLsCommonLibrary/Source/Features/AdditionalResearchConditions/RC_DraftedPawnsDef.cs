using Verse;

namespace DVeLsCommonLibrary.Features.AdditionalResearchConditions
{
    internal class RC_DraftedPawnsDef: ResearchConditionDef
    {
        protected int current;
        protected int amountRequired;

        public override bool IsMet()
        {
            current = Find.CurrentMap.mapPawns.FreeColonistsSpawned.Count(x => x.Drafted);
            return current >= amountRequired;
        }

        public override string CurrentStatus() => $"{current} / {amountRequired}";
    }
}
