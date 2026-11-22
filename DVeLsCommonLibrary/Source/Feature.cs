using System.Collections.Generic;
using System.Reflection;

namespace DVeLsCommonLibrary
{
    internal abstract class Feature
    {
        public readonly DCLFeature id;
        private List<MethodInfo> harmonyPatchCategories = [];

        public virtual int DrawOptions()
        {
            return 0;
        }
    }
}
