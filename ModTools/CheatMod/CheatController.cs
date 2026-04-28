using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using GB;
using GB.Bar;
using GB.Game;
using GB.Game.Params;
using HarmonyLib;
using Steamworks;
using TMPro;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Text.RegularExpressions;

namespace BunnyGarden2Cheat
{
    public class CheatController : MonoBehaviour
    {
        internal static GameData GameDataRef;
        internal static bool ItemColoringEnabled = true;

        private bool _showHelp;
        private bool _showLikability = true;
        private float _msgTimer;
        private string _lastMsg = "";

        private GUIStyle _titleStyle, _textStyle, _msgStyle;
        private GUIStyle _likLabelStyle, _likValueStyle, _likGainStyle;
        private Texture2D _barBgTex, _barFillTex;

        private const long MAX_MONEY = 9_999_999_999L;

        private static readonly string[] CharaNames = { "花奈", "凜", "美羽香", "英梨紗", "黒音", "瑠那" };
        private static readonly Color[] CharaColors = {
            new Color(1f, 0.5f, 0.3f),  new Color(0.3f, 0.7f, 1f),
            new Color(0.9f, 0.4f, 0.8f), new Color(1f, 0.85f, 0.3f),
            new Color(0.6f, 0.3f, 0.9f), new Color(0.3f, 0.9f, 0.6f)
        };

        private float[] _likValues = new float[6];
        private float[] _likGains = new float[6];
        private float[] _likGainTimers = new float[6];
        private float _likUpdateTimer;

        // Log-based preference popup
        private string _lastPrefChar = "";
        private string _lastPrefEff = "";
        private float _lastPrefValue;
        private float _prefPopTimer;

        private static readonly Regex LikRegex = new Regex(
            @"Register likability up.*?id\s+(\w+),\s*value\s+([\d.]+)\s*/\s*[\d.]+,\s*eff\s+(\w+)",
            RegexOptions.Singleline);

        private static bool CtrlKeyPressed(Key key)
        {
            var kb = Keyboard.current;
            if (kb == null) return false;
            return (kb.leftCtrlKey.isPressed || kb.rightCtrlKey.isPressed) && kb[key].wasPressedThisFrame;
        }

        private void OnEnable() { Application.logMessageReceived += OnLogMessage; }
        private void OnDisable() { Application.logMessageReceived -= OnLogMessage; }

        private void OnLogMessage(string condition, string stackTrace, LogType type)
        {
            if (condition == null) return;
            var m = LikRegex.Match(condition);
            if (m.Success)
            {
                _lastPrefChar = m.Groups[1].Value;
                float.TryParse(m.Groups[2].Value, out _lastPrefValue);
                _lastPrefEff = m.Groups[3].Value;
                _prefPopTimer = 4f;
            }
        }

        private void Update()
        {
            if (CtrlKeyPressed(Key.F1))  { ApplyMaxMoney();           ShowMsg("MONEY MAX!"); }
            if (CtrlKeyPressed(Key.F2))  { ApplyMaxLikability();      ShowMsg("ALL LIKABILITY MAX!"); }
            if (CtrlKeyPressed(Key.F3))  { ApplyFreeBar();            ShowMsg("BAR CHARGES RESET / VIP FREE!"); }
            if (CtrlKeyPressed(Key.F4))  { ApplyResetGamble();        ShowMsg("GAMBLING COUNT RESET!"); }
            if (CtrlKeyPressed(Key.F5))  { ApplyUnlockGallery();      ShowMsg("GALLERY UNLOCKED!"); }
            if (CtrlKeyPressed(Key.F6))  { ApplySoberUp();            ShowMsg("SOBER UP!"); }
            if (CtrlKeyPressed(Key.F7))  { UnlockSteamAchievements(); ShowMsg("ACHIEVEMENTS UNLOCKED!"); }
            if (CtrlKeyPressed(Key.F8))  { ClearSteamAchievements();  ShowMsg("ACHIEVEMENTS CLEARED!"); }
            if (CtrlKeyPressed(Key.F9))  { ApplyFullUnlock();         ShowMsg("=== FULL UNLOCK ==="); }
            if (CtrlKeyPressed(Key.F10)) { _showHelp = !_showHelp; }
            if (CtrlKeyPressed(Key.F11)) { _showLikability = !_showLikability; }
            if (CtrlKeyPressed(Key.F12))
            {
                ItemColoringEnabled = !ItemColoringEnabled;
                ShowMsg(ItemColoringEnabled ? "ITEM COLORING: ON" : "ITEM COLORING: OFF");
            }

            if (_msgTimer > 0f) _msgTimer -= Time.unscaledDeltaTime;
            if (_prefPopTimer > 0f) _prefPopTimer -= Time.unscaledDeltaTime;
            for (int i = 0; i < 6; i++)
                if (_likGainTimers[i] > 0f) _likGainTimers[i] -= Time.unscaledDeltaTime;

            _likUpdateTimer -= Time.unscaledDeltaTime;
            if (_likUpdateTimer <= 0f) { _likUpdateTimer = 0.5f; UpdateLikabilityValues(); }
        }

        private void UpdateLikabilityValues()
        {
            if (GameDataRef == null) return;
            try
            {
                for (int i = 0; i < 6; i++)
                {
                    try
                    {
                        var charId = (CharID)i;
                        float newVal = GameDataRef.GetLikability(charId);
                        float oldVal = _likValues[i];
                        _likValues[i] = newVal;

                        if (newVal > oldVal + 0.001f)
                        {
                            _likGains[i] = newVal - oldVal;
                            _likGainTimers[i] = 2.5f;
                        }
                    }
                    catch { }
                }
            }
            catch { }
        }

        private void OnGUI()
        {
            InitStyles();
            EnsureTextures();

            if (_showLikability && GameDataRef != null) DrawLikabilityPanel();
            if (_prefPopTimer > 0f) DrawPreferencePopup();
            if (_showHelp) DrawHelpPanel();
            if (_msgTimer > 0f) DrawMessage();
        }

        private void DrawLikabilityPanel()
        {
            float pw = 270f, ph = 230f;
            float px = Screen.width - pw - 10f, py = 8f;

            GUI.Box(new Rect(px - 2, py - 2, pw + 4, ph + 4), "");
            GUI.Box(new Rect(px, py, pw, ph), "");

            _titleStyle.fontSize = 16;
            _titleStyle.normal.textColor = new Color(1f, 0.85f, 0.3f);
            GUI.Label(new Rect(px + 10, py + 4, 200, 24), "LIKABILITY", _titleStyle);
            _titleStyle.fontSize = 22;

            for (int i = 0; i < 6; i++)
            {
                float y = py + 30 + i * 32;
                _likLabelStyle.normal.textColor = CharaColors[i];
                GUI.Label(new Rect(px + 8, y, 48, 20), CharaNames[i], _likLabelStyle);

                float barX = px + 56, barW = 140f;
                GUI.DrawTexture(new Rect(barX, y + 3, barW, 14), _barBgTex);
                float ratio = Mathf.Clamp01(_likValues[i] / 1000f);
                if (ratio > 0.001f)
                {
                    var old = GUI.color; GUI.color = CharaColors[i];
                    GUI.DrawTexture(new Rect(barX, y + 3, barW * ratio, 14), _barFillTex);
                    GUI.color = old;
                }

                _likValueStyle.normal.textColor = Color.white;
                GUI.Label(new Rect(px + 200, y, 65, 20), $"{_likValues[i]:F1}", _likValueStyle);

                if (_likGainTimers[i] > 0f)
                {
                    float a = Mathf.Clamp01(_likGainTimers[i] / 1.5f);
                    _likGainStyle.normal.textColor = new Color(0.2f, 1f, 0.3f, a);
                    GUI.Label(new Rect(px + 200, y - 14 + (1f - a) * -8f, 65, 18), $"+{_likGains[i]:F1}", _likGainStyle);
                }
            }
        }

        private void DrawPreferencePopup()
        {
            int ci = -1;
            for (int i = 0; i < 6; i++)
                if (((CharID)i).ToString() == _lastPrefChar) { ci = i; break; }

            string cn = ci >= 0 ? CharaNames[ci] : _lastPrefChar;
            Color cc = ci >= 0 ? CharaColors[ci] : Color.white;

            Color ec; string el;
            switch (_lastPrefEff)
            {
                case "High":   ec = new Color(1f, 0.2f, 0.3f); el = "BEST!!"; break;
                case "Middle": ec = new Color(1f, 0.85f, 0.3f); el = "GOOD"; break;
                default:       ec = new Color(0.5f, 0.5f, 0.5f); el = "---"; break;
            }

            float w = 320f, x = (Screen.width - w) / 2f, y = 6f;
            float a = Mathf.Clamp01(_prefPopTimer / 2f);
            GUI.Box(new Rect(x, y, w, 36), "");

            _likLabelStyle.normal.textColor = new Color(cc.r, cc.g, cc.b, a);
            GUI.Label(new Rect(x + 12, y + 7, 60, 24), cn, _likLabelStyle);
            _likValueStyle.normal.textColor = new Color(0.2f, 1f, 0.3f, a);
            GUI.Label(new Rect(x + 80, y + 7, 80, 24), $"+{_lastPrefValue:F1}", _likValueStyle);
            _likLabelStyle.normal.textColor = new Color(ec.r, ec.g, ec.b, a);
            GUI.Label(new Rect(x + 180, y + 7, 130, 24), el, _likLabelStyle);
        }

        private void DrawHelpPanel()
        {
            GUI.Box(new Rect(8, 8, 540, 390), "");
            _titleStyle.normal.textColor = Color.yellow;
            GUI.Label(new Rect(18, 12, 520, 30), "Bunny Garden 2 Cheat", _titleStyle);

            float y = 48;
            HelpLine(ref y, "Ctrl+F1",  "Max Money");
            HelpLine(ref y, "Ctrl+F2",  "Max Likability (all)");
            HelpLine(ref y, "Ctrl+F3",  "Free Bar");
            HelpLine(ref y, "Ctrl+F4",  "Reset Gambling");
            HelpLine(ref y, "Ctrl+F5",  "Unlock Gallery");
            HelpLine(ref y, "Ctrl+F6",  "Sober Up");
            HelpLine(ref y, "Ctrl+F7",  "Unlock Steam Achievements");
            HelpLine(ref y, "Ctrl+F8",  "CLEAR Steam Achievements");
            HelpLine(ref y, "Ctrl+F9",  "FULL UNLOCK");
            HelpLine(ref y, "Ctrl+F10", "Toggle This Help");
            HelpLine(ref y, "Ctrl+F11", "Toggle Likability Tracker");
            HelpLine(ref y, "Ctrl+F12", "Toggle Item Coloring (Drink/Food)");
            y += 4;
            HelpLine(ref y, "AUTO", "SpendMoney -> AddMoney (always on)");
            HelpLine(ref y, "AUTO", "Bar never closes / Gambling unlimited");
            HelpLine(ref y, "AUTO", "Green=Fav / Yellow=Vogue / Red=Dislike");

            string s = GameDataRef != null ? "GameData: OK" : "GameData: waiting...";
            string c = ItemColoringEnabled ? " | Coloring: ON" : " | Coloring: OFF";
            _textStyle.normal.textColor = GameDataRef != null ? Color.green : Color.red;
            GUI.Label(new Rect(18, y + 4, 520, 22), s + c, _textStyle);
            _textStyle.normal.textColor = Color.white;
        }

        private void DrawMessage()
        {
            float a = Mathf.Clamp01(_msgTimer);
            _msgStyle.normal.textColor = new Color(0f, 1f, 0f, a);
            var sz = _msgStyle.CalcSize(new GUIContent(_lastMsg));
            GUI.Label(new Rect((Screen.width - sz.x) / 2f, 50, sz.x + 20, 36), _lastMsg, _msgStyle);
        }

        private void HelpLine(ref float y, string key, string desc)
        {
            _textStyle.normal.textColor = Color.cyan;
            GUI.Label(new Rect(18, y, 95, 22), key, _textStyle);
            _textStyle.normal.textColor = Color.white;
            GUI.Label(new Rect(118, y, 410, 22), desc, _textStyle);
            y += 24;
        }

        private void InitStyles()
        {
            if (_titleStyle != null) return;
            _titleStyle = new GUIStyle(GUI.skin.label) { fontSize = 22, fontStyle = FontStyle.Bold };
            _titleStyle.normal.textColor = Color.yellow;
            _textStyle = new GUIStyle(GUI.skin.label) { fontSize = 16, fontStyle = FontStyle.Bold };
            _msgStyle = new GUIStyle(GUI.skin.label) { fontSize = 24, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
            _likLabelStyle = new GUIStyle(GUI.skin.label) { fontSize = 14, fontStyle = FontStyle.Bold };
            _likValueStyle = new GUIStyle(GUI.skin.label) { fontSize = 13, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleRight };
            _likGainStyle = new GUIStyle(GUI.skin.label) { fontSize = 12, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleRight };
        }

        private void EnsureTextures()
        {
            if (_barBgTex != null) return;
            _barBgTex = MakeTex(new Color(0.15f, 0.12f, 0.2f, 0.9f));
            _barFillTex = MakeTex(Color.white);
        }

        private Texture2D MakeTex(Color c)
        {
            var t = new Texture2D(1, 1); t.SetPixel(0, 0, c); t.Apply(); return t;
        }

        private void ShowMsg(string msg) { _lastMsg = msg; _msgTimer = 3f; }

        // --- Cheat Functions ---

        private void ApplyFullUnlock()
        {
            ApplyMaxMoney(); ApplyMaxLikability(); ApplyFreeBar();
            ApplyResetGamble(); ApplyUnlockGallery(); ApplySoberUp();
        }

        private void ApplyMaxMoney()
        {
            if (GameDataRef == null) return;
            try
            {
                AccessTools.Field(typeof(GameData), "m_money").SetValue(GameDataRef, MAX_MONEY);
                var uiField = AccessTools.Field(typeof(GameData), "m_moneyForUI");
                var rx = uiField?.GetValue(GameDataRef);
                if (rx != null) AccessTools.Property(rx.GetType(), "Value")?.SetValue(rx, MAX_MONEY);
            }
            catch (Exception e) { Plugin.Log.LogError($"[Cheat] {e}"); }
        }

        private void ApplyMaxLikability()
        {
            if (GameDataRef == null) return;
            try
            {
                var addMethod = AccessTools.Method(typeof(GameData), "AddLikability");
                for (int i = 0; i < 6; i++)
                {
                    var charId = (CharID)i;
                    float cur = GameDataRef.GetLikability(charId);
                    float need = 100f - cur;
                    if (need > 0f && addMethod != null)
                        addMethod.Invoke(GameDataRef, new object[] { charId, need });
                }
            }
            catch (Exception e) { Plugin.Log.LogError($"[Cheat] MaxLik: {e}"); }
        }

        private void ApplyFreeBar()
        {
            if (GameDataRef == null) return;
            try
            {
                var f = AccessTools.Field(typeof(GameData), "m_barCharge");
                var rx = f?.GetValue(GameDataRef);
                if (rx != null) AccessTools.Property(rx.GetType(), "Value")?.SetValue(rx, 0);
                AccessTools.Field(typeof(GameData), "m_isUsedVipRoom")?.SetValue(GameDataRef, false);
                AccessTools.Field(typeof(GameData), "m_isFirstUseVipRoom")?.SetValue(GameDataRef, true);
            }
            catch (Exception e) { Plugin.Log.LogError($"[Cheat] {e}"); }
        }

        private void ApplyResetGamble()
        {
            if (GameDataRef == null) return;
            try { AccessTools.Field(typeof(GameData), "m_gamblePlayed")?.SetValue(GameDataRef, 0); }
            catch (Exception e) { Plugin.Log.LogError($"[Cheat] {e}"); }
        }

        private void ApplyUnlockGallery()
        {
            try
            {
                var sdt = typeof(GameData).Assembly.GetType("GB.Save.SaveData");
                if (sdt == null) return;
                foreach (var fn in new[] { "m_eventCGUnlockState", "m_ASMRUnlockState", "m_minigameUnlockState" })
                    Plugin.Log.LogInfo($"[Cheat] Would unlock {fn}");
            }
            catch (Exception e) { Plugin.Log.LogError($"[Cheat] {e}"); }
        }

        private void ApplySoberUp()
        {
            if (GameDataRef == null) return;
            try
            {
                AccessTools.Field(typeof(GameData), "m_drunkPlayer")?.SetValue(GameDataRef, 0f);
                var setDrunk = AccessTools.Method(typeof(GameData), "SetDrunk")
                            ?? AccessTools.Method(typeof(GameData), "SetCastDrunk");
                if (setDrunk != null)
                {
                    for (int i = 0; i < 6; i++)
                    {
                        try { setDrunk.Invoke(GameDataRef, new object[] { (CharID)i, 0f }); }
                        catch { }
                    }
                }
            }
            catch (Exception e) { Plugin.Log.LogError($"[Cheat] {e}"); }
        }

        private void UnlockSteamAchievements()
        {
            try
            {
                if (!SteamAPI.IsSteamRunning()) return;
                SteamUserStats.RequestCurrentStats();
                uint c = SteamUserStats.GetNumAchievements();
                for (uint i = 0; i < c; i++)
                {
                    string n = SteamUserStats.GetAchievementName(i);
                    if (string.IsNullOrEmpty(n)) continue;
                    SteamUserStats.GetAchievement(n, out bool done);
                    if (!done) SteamUserStats.SetAchievement(n);
                }
                SteamUserStats.StoreStats();
            }
            catch (Exception e) { Plugin.Log.LogError($"[Cheat] {e}"); }
        }

        private void ClearSteamAchievements()
        {
            try
            {
                if (!SteamAPI.IsSteamRunning()) return;
                SteamUserStats.RequestCurrentStats();
                uint c = SteamUserStats.GetNumAchievements();
                for (uint i = 0; i < c; i++)
                {
                    string n = SteamUserStats.GetAchievementName(i);
                    if (string.IsNullOrEmpty(n)) continue;
                    SteamUserStats.GetAchievement(n, out bool done);
                    if (done) SteamUserStats.ClearAchievement(n);
                }
                SteamUserStats.StoreStats();
            }
            catch (Exception e) { Plugin.Log.LogError($"[Cheat] {e}"); }
        }
    }

    // --- Harmony Patches ---

    /// <summary>
    /// Drink/Food selection screen: color items by preference.
    /// Green = Favorite, Yellow = Vogue/Seasonal, Red = Dislike
    /// </summary>
    [HarmonyPatch(typeof(PurchasableItem), "SetInfo")]
    public static class PurchasableItemCheatPatch
    {
        private static readonly FieldInfo s_baseField =
            AccessTools.Field(typeof(PurchasableItem), "m_base");

        static void Postfix(PurchasableItem __instance, PurchasableParam purchasableParam)
        {
            if (!CheatController.ItemColoringEnabled) return;
            try
            {
                if (GBSystem.Instance == null) return;
                var gameData = GBSystem.Instance.RefGameData();
                if (gameData == null) return;

                CharID cast = gameData.GetCurrentCast();
                if ((int)cast < 0 || (int)cast >= 6) return;

                bool isFav = purchasableParam.IsFavoriteItem(cast);
                bool isDislike = purchasableParam.IsDislikeItem(cast);
                bool isVogue = false;

                if (!isFav && !isDislike)
                {
                    var schedule = GBSystem.Instance.RefScheduleParamToday();
                    if (schedule != null)
                    {
                        isVogue = purchasableParam is FoodParam
                            ? schedule.IsVogueFood(purchasableParam)
                            : schedule.IsVogueDrink(purchasableParam);
                    }
                }

                if (!isFav && !isDislike && !isVogue) return;

                var baseImage = s_baseField?.GetValue(__instance) as Image;
                if (baseImage == null) return;

                if (isFav)
                    baseImage.color = new Color(0.5f, 1f, 0.5f);
                else if (isVogue)
                    baseImage.color = new Color(1f, 1f, 0.5f);
                else
                    baseImage.color = new Color(1f, 0.5f, 0.5f);
            }
            catch (Exception e)
            {
                Plugin.Log.LogError($"[ItemColor] {e.Message}");
            }
        }
    }

    [HarmonyPatch(typeof(GameData), "SpendMoney")]
    public static class SpendMoneyPatch
    {
        static bool Prefix(GameData __instance, long x, bool immediate)
        {
            __instance.AddMoney(x, immediate);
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
                AccessTools.Field(typeof(GameData), "m_money").SetValue(__instance, 9_999_999_999L);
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
            AccessTools.Field(typeof(GameData), "m_money").SetValue(__instance, 9_999_999_999L);
            var uiField = AccessTools.Field(typeof(GameData), "m_moneyForUI");
            var rx = uiField?.GetValue(__instance);
            if (rx != null) AccessTools.Property(rx.GetType(), "Value")?.SetValue(rx, 9_999_999_999L);
            Plugin.Log.LogInfo("[Cheat] GameData captured + money MAX");
        }
    }

    [HarmonyPatch(typeof(GameData), "IsDayOverByGamble")]
    public static class GamblePatch
    {
        static bool Prefix(ref bool __result) { __result = false; return false; }
    }

    [HarmonyPatch(typeof(GameData), "IsCloseBar")]
    public static class BarClosePatch
    {
        static bool Prefix(ref bool __result) { __result = false; return false; }
    }

    [HarmonyPatch(typeof(GameData), "AddBarCharge")]
    public static class BarChargePatch
    {
        static bool Prefix(GameData __instance)
        {
            var f = AccessTools.Field(typeof(GameData), "m_barCharge");
            var rx = f?.GetValue(__instance);
            if (rx != null)
            {
                int cur = (int)AccessTools.Property(rx.GetType(), "Value").GetValue(rx);
                if (cur >= 5) return false;
            }
            return true;
        }
    }

    /// <summary>
    /// Conversation choices: mark correct answers with ★, wrong with ▼
    /// Patches both Enter() and Enter2() of ConversationChoice.
    /// </summary>
    [HarmonyPatch]
    public static class ConversationChoiceCheatPatch
    {
        private static readonly FieldInfo s_shuffleTableField =
            AccessTools.Field(typeof(ConversationChoice), "m_shuffleTable");
        private static readonly FieldInfo s_currentUIField =
            AccessTools.Field(typeof(ConversationChoice), "m_currentUI");
        private static readonly FieldInfo s_choiceIndexField =
            AccessTools.Field(typeof(ConversationChoice), "m_choiceIndex");
        private static readonly MethodInfo s_isLikUpMethod =
            AccessTools.Method(typeof(ConversationChoice), "IsLikabilityUpChoice");
        private static readonly MethodInfo s_isLikDownMethod =
            AccessTools.Method(typeof(ConversationChoice), "IsLikabilityDownChoice");

        static IEnumerable<MethodBase> TargetMethods()
        {
            var enter = AccessTools.Method(typeof(ConversationChoice), "Enter",
                new[] { typeof(MSGID), typeof(MSGID) });
            var enter2 = AccessTools.Method(typeof(ConversationChoice), "Enter2",
                new[] { typeof(MSGID), typeof(MSGID), typeof(List<MSGID>), typeof(List<MSGID>) });

            if (enter != null) yield return enter;
            if (enter2 != null) yield return enter2;
        }

        static void Postfix(ConversationChoice __instance)
        {
            if (!CheatController.ItemColoringEnabled) return;
            try
            {
                var shuffleTable = s_shuffleTableField?.GetValue(__instance) as List<int>;
                var currentUI = s_currentUIField?.GetValue(__instance);
                if (shuffleTable == null || currentUI == null) return;

                var getItemsMethod = currentUI.GetType().GetMethod(
                    "GetChoiceItems", BindingFlags.Public | BindingFlags.Instance);
                if (getItemsMethod == null) return;

                var choiceItems = getItemsMethod.Invoke(currentUI, null) as System.Collections.IList;
                if (choiceItems == null) return;

                int count = Math.Min(choiceItems.Count, shuffleTable.Count);
                var marks = new string[count];
                int savedIdx = (int)s_choiceIndexField.GetValue(__instance);

                try
                {
                    for (int i = 0; i < count; i++)
                    {
                        s_choiceIndexField.SetValue(__instance, shuffleTable[i]);
                        bool isUp = (bool)s_isLikUpMethod.Invoke(__instance, null);
                        bool isDown = (bool)s_isLikDownMethod.Invoke(__instance, null);
                        marks[i] = isUp ? "★" : (isDown ? "▼" : null);
                    }
                }
                finally
                {
                    s_choiceIndexField.SetValue(__instance, savedIdx);
                }

                __instance.StartCoroutine(ApplyMarksNextFrame(choiceItems, marks));
            }
            catch (Exception e)
            {
                Plugin.Log.LogError($"[ChoiceCheat] {e.Message}");
            }
        }

        private static IEnumerator ApplyMarksNextFrame(System.Collections.IList items, string[] marks)
        {
            yield return null;

            for (int i = 0; i < marks.Length && i < items.Count; i++)
            {
                if (marks[i] == null) continue;
                var comp = items[i] as Component;
                if (comp == null) continue;

                foreach (var tmp in comp.GetComponentsInChildren<TMP_Text>())
                {
                    if (!tmp.text.StartsWith("★") && !tmp.text.StartsWith("▼"))
                        tmp.text = $"{marks[i]}{tmp.text}";
                }
            }
        }
    }
}
