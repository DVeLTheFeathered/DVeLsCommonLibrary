using System;
using HarmonyLib;
using Verse;

namespace DVeLsCommonLibrary.Internal
{

    //[StaticConstructorOnStartup]
    //public static class HarmonyInstance
    //{
    //    static HarmonyInstance()
    //    {
    //        //if (Harmony.HasAnyPatches("DVeL.CommonLibrary")) return;
    //        //var harmony = new Harmony("DVeL.CommonLibrary");
            
    //        // TODO: remake it into foreach()
    //        var assembly = typeof(HarmonyInstance).Assembly;
    //        if (DCLFeatureManager.FeatureRequested(DCLFeatureId.CustomDrawStat))
    //        {
    //            try
    //            {
    //                harmony.PatchCategory(assembly, nameof(DCLFeatureId.CustomDrawStat));
    //            }
    //            catch (Exception e)
    //            {
    //                Log.Error($"DVeL.CommonLibrary. Applying Harmony patches for {nameof(DCLFeatureId.CustomDrawStat)} failed with exception.\r\nPossible reasons: Rimworld update or mod conflict\r\n{e}");
    //                throw;
    //            }
    //            Log.Message($"DVeL.CommonLibrary. Successfully applied Harmony patches for {nameof(DCLFeatureId.CustomDrawStat)}");
    //        }

    //        if (DCLFeatureManager.FeatureRequested(DCLFeatureId.AdditionalResearchConditions))
    //        {
    //            try
    //            {
    //                harmony.PatchCategory(assembly, nameof(DCLFeatureId.AdditionalResearchConditions));
    //            }
    //            catch (Exception e)
    //            {
    //                Log.Error($"DVeL.CommonLibrary. Applying Harmony patches for {nameof(DCLFeatureId.AdditionalResearchConditions)} failed with exception.\r\nPossible reasons: Rimworld update or mod conflict\r\n{e}");
    //                throw;
    //            }
    //            Log.Message($"DVeL.CommonLibrary. Successfully applied Harmony patches for {nameof(DCLFeatureId.AdditionalResearchConditions)}");
    //        }
    //    }
    //}

}