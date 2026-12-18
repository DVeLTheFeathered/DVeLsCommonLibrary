using System;
using System.Collections.Generic;

namespace DVeLsCommonLibrary.Features.CustomDrawStat
{
    internal class CustomDrawStatFeature : DCLFeature
    {
        internal override DCLFeatureId Id => DCLFeatureId.CustomDrawStat;
        internal override List<string> RequiredHarmonyPatchCategories => [nameof(DCLFeatureId.CustomDrawStat)];
        internal override List<Type> RequiredAlerts => [];
        
    }
}
