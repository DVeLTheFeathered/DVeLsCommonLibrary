using HarmonyLib;
using System;
using Verse;

namespace DVeLsCommonLibrary
{
    [StaticConstructorOnStartup]
    public static class DCLMain
    {
        static DCLMain()
        {
            DCLFeatureManager.ProcessRequests();
            ApplyHarmonyPatches();
        }

        private static void ApplyHarmonyPatches()
        {
            if (Harmony.HasAnyPatches("DVeL.CommonLibrary")) return;
            var harmony = new Harmony("DVeL.CommonLibrary");
            var assembly = typeof(DCLMain).Assembly;
            foreach (string category in DCLFeatureManager.requiredHarmonyPatchCategories) {
                try {
                    harmony.PatchCategory(assembly, category);
                }
                catch (Exception e) {
                    Log.Error($"DVeL.CommonLibrary. Applying Harmony patches category {category} failed with exception.\r\nPossible reasons: Rimworld update or mod conflict\r\n{e}");
                    throw;
                }
            }
        }
    }
}
