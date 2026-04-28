using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using System.Reflection;
using UnityEngine;

namespace BunnyGarden2Cheat
{
    [BepInPlugin(PluginInfo.PLUGIN_GUID, PluginInfo.PLUGIN_NAME, PluginInfo.PLUGIN_VERSION)]
    public class Plugin : BaseUnityPlugin
    {
        internal static ManualLogSource Log;

        private void Awake()
        {
            Log = Logger;
            Log.LogInfo("[BG2Cheat] Initializing...");

            var harmony = new Harmony(PluginInfo.PLUGIN_GUID);
            harmony.PatchAll(Assembly.GetExecutingAssembly());

            var go = new GameObject("BG2CheatController");
            GameObject.DontDestroyOnLoad(go);
            go.hideFlags = HideFlags.HideAndDontSave;
            go.AddComponent<CheatController>();

            Log.LogInfo("[BG2Cheat] Ready! Press Ctrl+F10 for help.");
        }
    }

    public static class PluginInfo
    {
        public const string PLUGIN_GUID = "com.jorian.bg2cheat";
        public const string PLUGIN_NAME = "Bunny Garden 2 Cheat";
        public const string PLUGIN_VERSION = "1.0.0";
    }
}
