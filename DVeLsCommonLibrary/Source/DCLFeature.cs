using System.Collections.Generic;

namespace DVeLsCommonLibrary
{
    internal abstract class DCLFeature
    {
        internal virtual DCLFeatureId Id => DCLFeatureId.Unspecified;
        internal virtual List<string> RequiredHarmonyPatchCategories => new List<string> {};
        internal virtual List<System.Type> RequiredAlerts => new List<System.Type> {};

        public virtual bool HasOptions => false;

        /// <returns>returns height in pixels</returns>
        public virtual int DrawOptions()
        {
            return 0;
        }

        
    }
}
