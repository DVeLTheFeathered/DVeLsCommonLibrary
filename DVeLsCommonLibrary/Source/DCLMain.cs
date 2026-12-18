using DVeLsCommonLibrary.Internal;
using HarmonyLib;
using System;
using System.Collections.Generic;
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
            List<string> alreadyAppliedCategories = [];
            foreach (DCLFeature feature in DCLFeatureManager.requestedFeatures) {
                try {
                    foreach (string category in feature.RequiredHarmonyPatchCategories) {
                        if (!alreadyAppliedCategories.Contains(category)) {
                            alreadyAppliedCategories.Add(category);
                            harmony.PatchCategory(assembly, category);
                        }
                    }
                }
                catch (Exception e) {
                    Log.Error($"DVeL.CommonLibrary. Applying Harmony patches for {feature.Id} failed with exception.\r\nPossible reasons: Rimworld update or mod conflict\r\n{e}");
                    throw;
                }
                Log.Message($"DVeL.CommonLibrary. Successfully applied Harmony patches for {feature.Id}");
            }
        }
    }
}
