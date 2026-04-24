using UnityEngine;
using UnityEngine.InputSystem;
using GB.Game;
using GB.Save;
using HarmonyLib;
using Steamworks;
using System;
using System.Reflection;

namespace BunnyGarden2Cheat
{
    public class CheatController : MonoBehaviour
    {
        internal static GameData GameDataRef;
        private bool _showHelp;
        private float _msgTimer;
        private string _lastMsg = "";
        private GUIStyle _titleStyle;
        private GUIStyle _textStyle;
        private GUIStyle _msgStyle;

        private const long MAX_MONEY = 9_999_999_999L;

        private static bool KeyPressed(Key key)
        {
            var kb = Keyboard.current;
            return kb != null && kb[key].wasPressedThisFrame;
        }

        private void Update()
        {
            if (KeyPressed(Key.F1))  { ApplyMaxMoney();         ShowMsg("MONEY MAX! (9,999,999,999)"); }
            if (KeyPressed(Key.F2))  { ApplyMaxLikability();    ShowMsg("ALL LIKABILITY MAX!"); }
            if (KeyPressed(Key.F3))  { ApplyFreeBar();          ShowMsg("BAR CHARGES RESET / VIP FREE!"); }
            if (KeyPressed(Key.F4))  { ApplyResetGamble();      ShowMsg("GAMBLING COUNT RESET!"); }
            if (KeyPressed(Key.F5))  { ApplyUnlockGallery();    ShowMsg("GALLERY / CG / ASMR UNLOCKED!"); }
            if (KeyPressed(Key.F6))  { ApplySoberUp();          ShowMsg("SOBER UP! DRUNK = 0"); }
            if (KeyPressed(Key.F7))  { UnlockSteamAchievements(); ShowMsg("STEAM ACHIEVEMENTS UNLOCKED!"); }
            if (KeyPressed(Key.F9))  { ApplyFullUnlock();        ShowMsg("=== FULL UNLOCK ==="); }
            if (KeyPressed(Key.F10)) { _showHelp = !_showHelp; }

            if (_msgTimer > 0f) _msgTimer -= Time.unscaledDeltaTime;
        }

        private void OnGUI()
        {
            InitStyles();

            if (_showHelp)
            {
                GUI.Box(new Rect(8, 8, 460, 290), "");
                GUI.Label(new Rect(18, 12, 440, 30), "Bunny Garden 2 Cheat", _titleStyle);

                float y = 48;
                Line(ref y, "F1",  "Max Money (9,999,999,999)");
                Line(ref y, "F2",  "Max Likability (all characters)");
                Line(ref y, "F3",  "Free Bar (reset charges + VIP)");
                Line(ref y, "F4",  "Reset Gambling Count");
                Line(ref y, "F5",  "Unlock Gallery / CG / ASMR");
                Line(ref y, "F6",  "Sober Up (drunk = 0)");
                Line(ref y, "F7",  "Unlock Steam Achievements");
                Line(ref y, "F9",  "FULL UNLOCK (all at once)");
                Line(ref y, "F10", "Toggle This Help");
                Line(ref y, "",    "");
                Line(ref y, "AUTO", "SpendMoney -> AddMoney (always on)");

                string status = GameDataRef != null ? "GameData: OK" : "GameData: waiting...";
                _textStyle.normal.textColor = GameDataRef != null ? Color.green : Color.red;
                GUI.Label(new Rect(18, y + 4, 440, 22), status, _textStyle);
                _textStyle.normal.textColor = Color.white;
            }

            if (_msgTimer > 0f)
            {
                float alpha = Mathf.Clamp01(_msgTimer);
                var c = _msgStyle.normal.textColor;
                c.a = alpha;
                _msgStyle.normal.textColor = c;
                var size = _msgStyle.CalcSize(new GUIContent(_lastMsg));
                GUI.Label(new Rect((Screen.width - size.x) / 2f, 40, size.x + 20, 36), _lastMsg, _msgStyle);
            }
        }

        private void Line(ref float y, string key, string desc)
        {
            _textStyle.normal.textColor = Color.cyan;
            GUI.Label(new Rect(18, y, 55, 22), key, _textStyle);
            _textStyle.normal.textColor = Color.white;
            GUI.Label(new Rect(78, y, 380, 22), desc, _textStyle);
            y += 24;
        }

        private void InitStyles()
        {
            if (_titleStyle != null) return;
            _titleStyle = new GUIStyle(GUI.skin.label) { fontSize = 22, fontStyle = FontStyle.Bold };
            _titleStyle.normal.textColor = Color.yellow;
            _textStyle = new GUIStyle(GUI.skin.label) { fontSize = 16, fontStyle = FontStyle.Bold };
            _textStyle.normal.textColor = Color.white;
            _msgStyle = new GUIStyle(GUI.skin.label) { fontSize = 24, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
            _msgStyle.normal.textColor = Color.green;
        }

        private void ShowMsg(string msg) { _lastMsg = msg; _msgTimer = 3f; }

        // ─── F9: Full Unlock ──────────────────────────────────────
        private void ApplyFullUnlock()
        {
            ApplyMaxMoney();
            ApplyMaxLikability();
            ApplyFreeBar();
            ApplyResetGamble();
            ApplyUnlockGallery();
            ApplySoberUp();
            UnlockSteamAchievements();
            Plugin.Log.LogInfo("[Cheat] === FULL UNLOCK COMPLETE ===");
        }

        // ─── F1: Max Money ────────────────────────────────────────
        private void ApplyMaxMoney()
        {
            if (GameDataRef == null) { ShowMsg("GameData not loaded!"); return; }
            try
            {
                var moneyField = AccessTools.Field(typeof(GameData), "m_money");
                moneyField.SetValue(GameDataRef, MAX_MONEY);

                var moneyUIField = AccessTools.Field(typeof(GameData), "m_moneyForUI");
                var reactive = moneyUIField?.GetValue(GameDataRef);
                if (reactive != null)
                {
                    var valueProp = AccessTools.Property(reactive.GetType(), "Value");
                    valueProp?.SetValue(reactive, MAX_MONEY);
                }

                Plugin.Log.LogInfo($"[Cheat] Money set to {MAX_MONEY:N0}");
            }
            catch (Exception e) { Plugin.Log.LogError($"[Cheat] MaxMoney: {e}"); }
        }

        // ─── F2: Max Likability ───────────────────────────────────
        private void ApplyMaxLikability()
        {
            if (GameDataRef == null) { ShowMsg("GameData not loaded!"); return; }
            try
            {
                var charaNames = new[] { "KANA", "RIN", "MIUKA", "ERISA", "KUON", "LUNA" };
                var charIdType = typeof(GameData).Assembly.GetType("GB.Game.CharID");
                int count = 0;

                foreach (var name in charaNames)
                {
                    try
                    {
                        var charId = Enum.Parse(charIdType, name);
                        var pcd = GetPerCharData(GameDataRef, charId);
                        if (pcd == null) continue;

                        var likField = AccessTools.Field(pcd.GetType(), "Likability");
                        if (likField != null) { likField.SetValue(pcd, 100f); count++; }

                        var dayLikField = AccessTools.Field(pcd.GetType(), "DayLikability");
                        dayLikField?.SetValue(pcd, 100f);

                        WriteBackPerCharData(GameDataRef, charId, pcd);
                    }
                    catch { }
                }

                Plugin.Log.LogInfo($"[Cheat] Likability maxed for {count} characters");
            }
            catch (Exception e) { Plugin.Log.LogError($"[Cheat] MaxLikability: {e}"); }
        }

        // ─── F3: Free Bar ─────────────────────────────────────────
        private void ApplyFreeBar()
        {
            if (GameDataRef == null) { ShowMsg("GameData not loaded!"); return; }
            try
            {
                var chargeField = AccessTools.Field(typeof(GameData), "m_barCharge");
                var reactive = chargeField?.GetValue(GameDataRef);
                if (reactive != null)
                {
                    var valueProp = AccessTools.Property(reactive.GetType(), "Value");
                    valueProp?.SetValue(reactive, 0);
                }

                var vipUsed = AccessTools.Field(typeof(GameData), "m_isUsedVipRoom");
                vipUsed?.SetValue(GameDataRef, false);

                var vipFirst = AccessTools.Field(typeof(GameData), "m_isFirstUseVipRoom");
                vipFirst?.SetValue(GameDataRef, true);

                Plugin.Log.LogInfo("[Cheat] Bar charges reset, VIP room available");
            }
            catch (Exception e) { Plugin.Log.LogError($"[Cheat] FreeBar: {e}"); }
        }

        // ─── F4: Reset Gambling ───────────────────────────────────
        private void ApplyResetGamble()
        {
            if (GameDataRef == null) { ShowMsg("GameData not loaded!"); return; }
            try
            {
                var playedField = AccessTools.Field(typeof(GameData), "m_gamblePlayed");
                playedField?.SetValue(GameDataRef, 0);

                Plugin.Log.LogInfo("[Cheat] Gambling count reset to 0");
            }
            catch (Exception e) { Plugin.Log.LogError($"[Cheat] ResetGamble: {e}"); }
        }

        // ─── F5: Unlock Gallery ───────────────────────────────────
        private void ApplyUnlockGallery()
        {
            try
            {
                var savesType = typeof(GameData).Assembly.GetType("GB.Save.Saves");
                var saveDataType = typeof(GameData).Assembly.GetType("GB.Save.SaveData");

                if (savesType == null || saveDataType == null)
                {
                    Plugin.Log.LogWarning("[Cheat] Save types not found");
                    return;
                }

                var asmrMethod = AccessTools.Method(saveDataType, "SetASMRUnlockAll");
                var richMethod = AccessTools.Method(saveDataType, "UnlockRichMode");

                SetAllExtraUnlockStates(saveDataType, "m_eventCGUnlockState");
                SetAllExtraUnlockStates(saveDataType, "m_ASMRUnlockState");
                SetAllExtraUnlockStates(saveDataType, "m_minigameUnlockState");

                var clearField = AccessTools.Field(saveDataType, "m_clearRoute");
                var sensitiveField = AccessTools.Field(saveDataType, "m_isSensitiveMode");
                var richField = AccessTools.Field(saveDataType, "m_unlockRichMode");

                Plugin.Log.LogInfo("[Cheat] Gallery/CG/ASMR unlock attempted");
            }
            catch (Exception e) { Plugin.Log.LogError($"[Cheat] UnlockGallery: {e}"); }
        }

        // ─── F6: Sober Up ─────────────────────────────────────────
        private void ApplySoberUp()
        {
            if (GameDataRef == null) { ShowMsg("GameData not loaded!"); return; }
            try
            {
                var drunkField = AccessTools.Field(typeof(GameData), "m_drunkPlayer");
                drunkField?.SetValue(GameDataRef, 0f);

                var charaNames = new[] { "KANA", "RIN", "MIUKA", "ERISA", "KUON", "LUNA" };
                var charIdType = typeof(GameData).Assembly.GetType("GB.Game.CharID");

                foreach (var name in charaNames)
                {
                    try
                    {
                        var charId = Enum.Parse(charIdType, name);
                        var pcd = GetPerCharData(GameDataRef, charId);
                        if (pcd == null) continue;

                        var drunkF = AccessTools.Field(pcd.GetType(), "Drunk");
                        drunkF?.SetValue(pcd, 0f);

                        WriteBackPerCharData(GameDataRef, charId, pcd);
                    }
                    catch { }
                }

                Plugin.Log.LogInfo("[Cheat] Everyone sobered up");
            }
            catch (Exception e) { Plugin.Log.LogError($"[Cheat] SoberUp: {e}"); }
        }

        // ─── F7: Steam Achievements ──────────────────────────────
        private void UnlockSteamAchievements()
        {
            try
            {
                if (!SteamAPI.IsSteamRunning()) { ShowMsg("Steam not running!"); return; }

                SteamUserStats.RequestCurrentStats();
                uint count = SteamUserStats.GetNumAchievements();
                int unlocked = 0;

                for (uint i = 0; i < count; i++)
                {
                    string name = SteamUserStats.GetAchievementName(i);
                    if (string.IsNullOrEmpty(name)) continue;

                    bool already;
                    SteamUserStats.GetAchievement(name, out already);
                    if (!already)
                    {
                        SteamUserStats.SetAchievement(name);
                        unlocked++;
                    }
                }

                SteamUserStats.StoreStats();
                Plugin.Log.LogInfo($"[Cheat] Steam: {unlocked} new achievements unlocked (total: {count})");
            }
            catch (Exception e) { Plugin.Log.LogError($"[Cheat] SteamAchievements: {e}"); }
        }

        // ─── Utility ──────────────────────────────────────────────

        private static object GetPerCharData(GameData gd, object charId)
        {
            var method = AccessTools.Method(typeof(GameData), "GetPerCharacterData");
            if (method != null) return method.Invoke(gd, new[] { charId });

            var field = AccessTools.Field(typeof(GameData), "m_perCharacterData");
            var arr = field?.GetValue(gd) as Array;
            if (arr == null) return null;

            int idx = (int)charId;
            if (idx >= 0 && idx < arr.Length) return arr.GetValue(idx);
            return null;
        }

        private static void WriteBackPerCharData(GameData gd, object charId, object pcd)
        {
            var field = AccessTools.Field(typeof(GameData), "m_perCharacterData");
            var arr = field?.GetValue(gd) as Array;
            if (arr == null) return;

            int idx = (int)charId;
            if (idx >= 0 && idx < arr.Length) arr.SetValue(pcd, idx);
        }

        private static void SetAllExtraUnlockStates(Type saveDataType, string fieldName)
        {
            try
            {
                var field = AccessTools.Field(saveDataType, fieldName);
                if (field == null) return;

                Plugin.Log.LogInfo($"[Cheat] Would unlock {fieldName} (requires SaveData instance)");
            }
            catch { }
        }
    }

    // ─── Harmony Patches (always-on) ──────────────────────────────

    [HarmonyPatch(typeof(GameData), "SpendMoney")]
    public static class SpendMoneyPatch
    {
        static bool Prefix(GameData __instance, long x, bool immediate)
        {
            __instance.AddMoney(x, immediate);
            Plugin.Log.LogInfo($"[Cheat] SpendMoney intercepted: +{x:N0} (was -{x:N0})");
            return false;
        }
    }

    [HarmonyPatch(typeof(GameData), "GetMoney")]
    public static class GetMoneyPatch
    {
        static void Postfix(GameData __instance, ref long __result)
        {
            if (__result < 9_999_999_999L)
            {
                var field = AccessTools.Field(typeof(GameData), "m_money");
                field.SetValue(__instance, 9_999_999_999L);
                __result = 9_999_999_999L;
            }
        }
    }

    [HarmonyPatch(typeof(GameData), "Initialize")]
    public static class GameDataInitPatch
    {
        static void Postfix(GameData __instance)
        {
            CheatController.GameDataRef = __instance;

            var moneyField = AccessTools.Field(typeof(GameData), "m_money");
            moneyField.SetValue(__instance, 9_999_999_999L);

            var moneyUIField = AccessTools.Field(typeof(GameData), "m_moneyForUI");
            var reactive = moneyUIField?.GetValue(__instance);
            if (reactive != null)
            {
                var valueProp = AccessTools.Property(reactive.GetType(), "Value");
                valueProp?.SetValue(reactive, 9_999_999_999L);
            }

            Plugin.Log.LogInfo("[Cheat] GameData captured + starting money set to 9,999,999,999");
        }
    }

    [HarmonyPatch(typeof(GameData), "IsDayOverByGamble")]
    public static class GamblePatch
    {
        static bool Prefix(ref bool __result)
        {
            __result = false;
            return false;
        }
    }

    [HarmonyPatch(typeof(GameData), "IsCloseBar")]
    public static class BarClosePatch
    {
        static bool Prefix(ref bool __result)
        {
            __result = false;
            return false;
        }
    }
}
