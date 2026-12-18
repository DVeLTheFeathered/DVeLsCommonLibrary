using System;
using System.Collections.Generic;

namespace DVeLsCommonLibrary.Features.AdditionalResearchConditions
{
    internal class AdditionalResearchConditionsFeature : DCLFeature
    {
        internal override DCLFeatureId Id => DCLFeatureId.AdditionalResearchConditions;
        internal override List<string> RequiredHarmonyPatchCategories => [nameof(DCLFeatureId.AdditionalResearchConditions)];
        internal override List<Type> RequiredAlerts => [typeof(Alert_ResearchConditions)];
    }
}
