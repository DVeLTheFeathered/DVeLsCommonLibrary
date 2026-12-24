using DVeLsCommonLibrary.Internal;
using HarmonyLib;
using RimWorld;
using System;
using System.Collections.Generic;
using System.Linq;
using Verse;

namespace DVeLsCommonLibrary
{
    public static class DCLFeatureManager
    {
        private static List<DCLFeature> allFeatures;
        private static List<DCLFeatureId> requestedFeaturesIds = [];
        internal static List<DCLFeature> requestedFeatures;
        private static List<System.Type> requiredAlerts = [];
        internal static List<string> requiredHarmonyPatchCategories = [];

        // FeatureRequested is called during Mod initialization by other mods, calling static constructor,
        // so DCLFeatureManager can not have StaticConstructorOnStartup, the loading order will be messed up

        /// <summary> Features should be requested at Mod constructor </summary>
        /// <param name="requester">Preferably ModContentPack.PackageIdPlayerFacing, but can be anything</param>
        public static void RequestFeatures(string requester, params List<DCLFeatureId> features)
        {
            Log.Message($"DVeL.CommonLibrary. {(requester.NullOrEmpty() ? "Someone" : requester)} requests features: {string.Join(", ", features)}");
            requestedFeaturesIds.AddRangeUnique(features);
        }
        
        internal static void ProcessRequests()
        {
            allFeatures =
                typeof(DCLFeature)
                .AllSubclassesNonAbstract()
                .Select(type => Activator.CreateInstance(type) as DCLFeature)
                .ToList();
            
            // Active features. Only features with proper DCLFeature class will be viable;
            requestedFeatures = allFeatures.Where(f => requestedFeaturesIds.Contains(f.Id)).ToList();

            requiredHarmonyPatchCategories.AddUnique("Internal");
            foreach (DCLFeature feature in requestedFeatures) {
                requiredAlerts.AddRangeUnique(feature.RequiredAlerts);
                requiredHarmonyPatchCategories.AddRangeUnique(feature.RequiredHarmonyPatchCategories);
                foreach (KeyValuePair<string, string> compatPair in feature.CompatibilityPatches) {
                    if (LoadedModManager.RunningModsListForReading.Any(pack => pack.PackageIdPlayerFacing == compatPair.Key)) {
                        requiredHarmonyPatchCategories.AddUnique(compatPair.Value);
                    }
                }
            }
            requiredAlerts.RemoveWhere(x => !x.IsSubclassOf(typeof(Alert_DCL)));
        }

        internal static bool AlertIsRequired(Alert alert) => requiredAlerts.Contains(alert.GetType());
    }
}
