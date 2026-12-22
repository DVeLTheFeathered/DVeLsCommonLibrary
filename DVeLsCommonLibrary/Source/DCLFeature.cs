using System.Collections.Generic;
using System.Configuration.Assemblies;

namespace DVeLsCommonLibrary
{
    internal abstract class DCLFeature
    {
        internal virtual DCLFeatureId Id => DCLFeatureId.Unspecified;
        internal virtual List<string> RequiredHarmonyPatchCategories => [];
        internal virtual List<System.Type> RequiredAlerts => [];
        internal virtual List<string> RequiresCompatibility => [];
        /// <summary>
        /// (ModContentPack.PackageIdPlayerFacing, HarmonyPatchCategory)
        /// </summary>
        internal virtual Dictionary<string, string> CompatibilityPatches => [];


        public virtual bool HasOptions => false;
        //public virtual bool HasCompatibilityOptions => false;

        /// <returns>returns height in pixels</returns>
        public virtual int DrawOptions()
        {
            return 0;
        }

        
    }
}
