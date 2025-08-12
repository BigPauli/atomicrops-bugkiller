using BepInEx;
using HarmonyLib;
using Atomicrops.Game.Loot;
using Atomicrops.Core.Upgrades;
using Atomicrops.Game.Data;
using Atomicrops.Game.Upgrades;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using UnityEngine;

namespace BugKiller
{
    public static class MyPluginInfo
    {
        public const string PLUGIN_GUID = "pauli.plugin.BugKiller";
        public const string PLUGIN_NAME = "BugKiller";
        public const string PLUGIN_VERSION = "1.0.0";
    }

    [BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
    public class Plugin : BaseUnityPlugin
    {
        public static BepInEx.Logging.ManualLogSource Log;

        private void Awake()
        {
            Log = Logger;
            Logger.LogInfo($"Plugin {MyPluginInfo.PLUGIN_GUID} is loaded!");
            new Harmony(MyPluginInfo.PLUGIN_GUID).PatchAll();
        }
    }

    [HarmonyPatch(typeof(UpgradesCollection), "_addStack")]
    class Patch_UpgradesCollection__addStack
    {
        static bool Prefix(UpgradesCollection __instance, UpgradeDef def, int amount)
        {
            var orderAddedRef   = HarmonyLib.AccessTools.FieldRefAccess<UpgradesCollection, List<UpgradeDef>>("_orderAdded");
            var collectionRef   = HarmonyLib.AccessTools.FieldRefAccess<UpgradesCollection, Dictionary<UpgradeDef, int>>("_collection");

            var orderAdded = orderAddedRef(__instance);
            if (orderAdded == null)
            {
                orderAdded = new List<UpgradeDef>();
                orderAddedRef(__instance) = orderAdded;
            }
            if (!orderAdded.Contains(def))
                orderAdded.Add(def);

            var collection = collectionRef(__instance);
            if (collection == null)
            {
                collection = new Dictionary<UpgradeDef, int>();
                collectionRef(__instance) = collection;
            }
            if (!collection.ContainsKey(def))
                collection.Add(def, 0);

            // add the amount variable instead of 1
            collection[def] = collection[def] + amount;

            return false;
        }
    }

}
