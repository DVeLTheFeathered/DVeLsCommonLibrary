using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using RimWorld;
using Verse;

namespace DVeLsCommonLibrary.Features.AdditionalResearchConditions
{
    public class RC_HoldEntitiesDef : ResearchConditionDef
    {
        private int targetAmountRequired = 0;
        private int currentTargets = 0;
        private PawnKindDef targetPawnKindDef;
        private static ConditionalWeakTable<Map, ListerBuildings.TrackingScope> weakScopes = new ConditionalWeakTable<Map, ListerBuildings.TrackingScope>();
        private static Dictionary<Map, ListerBuildings.TrackingScope> scopes = new Dictionary<Map, ListerBuildings.TrackingScope>();
        private static ListerBuildings.TrackingScope platformsHasSet;
        private static List<Building_HoldingPlatform> Platforms;

        // check CompProperties_EntityHolderPlatform 
        public override bool IsMet()
        {
            currentTargets = 0;
            
            //System.WeakReference<MapComponent> weakMapComponent;
            //ListerBuildings.TrackingScope scope = scopes.TryGetValue(map);
            //if (scope is null)
            //{
            //    scope = map.listerBuildings.Track(x => ThingRequestGroup.EntityHolder.Includes(x.def));
            //    scope.tracked.AddRange(map.listerBuildings.AllBuildingsColonistOfGroup(ThingRequestGroup.EntityHolder));
            //    scopes.Add(map, scope);
            //}

            var studiable = Find.StudyManager.GetStudiableThingsAndPlatforms(Find.CurrentMap);
            foreach (var thing in studiable)
            {
                if ((thing as Building_HoldingPlatform)?.HeldPawn?.kindDef == targetPawnKindDef) currentTargets++;
            }

            //List<Building> holders = map.listerBuildings.AllBuildingsColonistOfGroup(ThingRequestGroup.EntityHolder);
            //foreach (var holder in holders)
            //{
            //    if (holder.GetComp<CompEntityHolder>()?.HeldPawn?.kindDef == targetPawnKindDef)
            //        currentTargets++;
            //}
            return currentTargets >= targetAmountRequired;
        }
        public override string CurrentStatus() => $"{currentTargets} / {targetAmountRequired}";
    }
}
