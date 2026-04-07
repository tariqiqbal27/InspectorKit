// ============================================================
//  InspectorKit — InspectorKitGUI
//  Shared GUI drawing utilities and styles used across all
//  InspectorKit drawers and the universal editor.
//
//  This is an Editor-only class. Do not reference from runtime code.
// ============================================================
#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace InspectorKit.Editor {

    // Centralized GUI styles and drawing helpers for InspectorKit.
    // Lazy-initialized (built on first use, not on domain reload).
    public static class InspectorKitGUI {

        // ── Styles ─────────────────────────────────────────────
        private static GUIStyle _groupHeaderStyle;
        private static GUIStyle _groupHeaderCenteredStyle;
        private static GUIStyle _boxStyle;
        private static GUIStyle _buttonSmall;
        private static GUIStyle _buttonNormal;
        private static GUIStyle _buttonLarge;
        private static GUIStyle _progressBarLabelStyle;
        private static GUIStyle _tabActiveStyle;
        private static GUIStyle _tabIdleStyle;
        private static bool     _initialized;

        public static GUIStyle GroupHeader         { get { Init(); return _groupHeaderStyle;         } }
        public static GUIStyle GroupHeaderCentered { get { Init(); return _groupHeaderCenteredStyle; } }
        public static GUIStyle Box                 { get { Init(); return _boxStyle;                 } }
        public static GUIStyle ButtonSmall         { get { Init(); return _buttonSmall;              } }
        public static GUIStyle ButtonNormal        { get { Init(); return _buttonNormal;             } }
        public static GUIStyle ButtonLarge         { get { Init(); return _buttonLarge;              } }
        public static GUIStyle ProgressBarLabel    { get { Init(); return _progressBarLabelStyle;    } }
        public static GUIStyle TabActive           { get { Init(); return _tabActiveStyle;           } }
        public static GUIStyle TabIdle             { get { Init(); return _tabIdleStyle;             } }

        private static void Init() {
            if (_initialized) return;
            _initialized = true;

            bool dark = EditorGUIUtility.isProSkin;

            // ── Box header — left-aligned
            _groupHeaderStyle = new GUIStyle(EditorStyles.boldLabel) {
                fontSize  = 11,
                alignment = TextAnchor.MiddleLeft,
                padding   = new RectOffset(6, 0, 0, 0),
                normal    = { textColor = dark ? new Color(0.9f, 0.9f, 0.9f) : new Color(0.1f, 0.1f, 0.1f) }
            };

            // ── Box header — centered
            _groupHeaderCenteredStyle = new GUIStyle(_groupHeaderStyle) {
                alignment = TextAnchor.MiddleCenter,
                padding   = new RectOffset(0, 0, 0, 0)
            };

            // ── Box container — slightly inset, subtle border
            _boxStyle = new GUIStyle() {
                padding = new RectOffset(8, 8, 6, 8),
                margin  = new RectOffset(0, 0, 0, 4),
                normal  = {
                    background = MakeTex(dark
                        ? new Color(0.19f, 0.19f, 0.19f, 1f)
                        : new Color(0.82f, 0.82f, 0.82f, 1f))
                }
            };

            // ── Buttons
            _buttonSmall = new GUIStyle(GUI.skin.button) {
                fontSize    = 10,
                fixedHeight = 20
            };
            _buttonNormal = new GUIStyle(GUI.skin.button) {
                fontSize    = 11,
                fixedHeight = 24,
                fontStyle   = FontStyle.Bold
            };
            _buttonLarge = new GUIStyle(GUI.skin.button) {
                fontSize    = 13,
                fixedHeight = 32,
                fontStyle   = FontStyle.Bold
            };

            // ── Progress bar label
            _progressBarLabelStyle = new GUIStyle(EditorStyles.label) {
                alignment = TextAnchor.MiddleCenter,
                fontStyle = FontStyle.Bold,
                normal    = { textColor = Color.white }
            };

            // ── Tab buttons
            Color tabActiveBg  = dark ? new Color(0.27f, 0.27f, 0.27f) : new Color(0.76f, 0.76f, 0.76f);
            Color tabIdleBg    = dark ? new Color(0.21f, 0.21f, 0.21f) : new Color(0.87f, 0.87f, 0.87f);

            _tabActiveStyle = new GUIStyle(EditorStyles.miniButton) {
                fontStyle   = FontStyle.Bold,
                fixedHeight = 22,
                padding     = new RectOffset(8, 8, 2, 2),
                normal      = { textColor   = dark ? new Color(0.9f, 0.9f, 0.9f) : new Color(0.1f, 0.1f, 0.1f),
                                background  = MakeTex(tabActiveBg) },
                hover       = { textColor   = dark ? Color.white : Color.black,
                                background  = MakeTex(tabActiveBg) }
            };
            _tabIdleStyle = new GUIStyle(_tabActiveStyle) {
                fontStyle = FontStyle.Normal,
                normal    = { textColor  = dark ? new Color(0.65f, 0.65f, 0.65f) : new Color(0.35f, 0.35f, 0.35f),
                              background = MakeTex(tabIdleBg) },
                hover     = { textColor  = dark ? new Color(0.85f, 0.85f, 0.85f) : new Color(0.15f, 0.15f, 0.15f),
                              background = MakeTex(tabActiveBg) }
            };
        }

        // Creates a 1×1 solid-colour Texture2D for GUIStyle backgrounds
        private static Texture2D MakeTex(Color col) {
            var tex = new Texture2D(1, 1);
            tex.SetPixel(0, 0, col);
            tex.Apply();
            return tex;
        }

        // ── Colour helpers ──────────────────────────────────────

        public static Color ErrorColor   => new(1f, 0.35f, 0.35f, 0.9f);
        public static Color WarningColor => new(1f, 0.85f, 0.2f,  0.9f);
        public static Color InfoColor    => new(0.4f, 0.8f, 1f,   0.9f);
        public static Color BoxBg        => EditorGUIUtility.isProSkin
            ? new Color(0.24f, 0.24f, 0.24f)
            : new Color(0.80f, 0.80f, 0.80f);
        public static Color AccentBlue   => new Color(0.25f, 0.55f, 1.0f);

        // ── Drawing helpers ─────────────────────────────────────

        /// <summary>Draws a 1px horizontal divider line.</summary>
        public static void DrawSeparator(float opacity = 0.3f) {
            EditorGUILayout.Space(2);
            Rect r = EditorGUILayout.GetControlRect(false, 1f);
            Color c = EditorGUIUtility.isProSkin
                ? new Color(1, 1, 1, opacity)
                : new Color(0, 0, 0, opacity);
            EditorGUI.DrawRect(r, c);
            EditorGUILayout.Space(2);
        }

        /// <summary>Draws a coloured info/warning/error HelpBox.</summary>
        public static void DrawInfoBox(string message, InspectorKit.InfoBoxType type) {
            MessageType msgType = type switch {
                InfoBoxType.Warning => MessageType.Warning,
                InfoBoxType.Error   => MessageType.Error,
                _                   => MessageType.Info
            };
            EditorGUILayout.HelpBox(message, msgType);
        }

        /// <summary>Draws a coloured progress bar with centered text label.</summary>
        public static void DrawProgressBar(Rect rect, float value, float max,
            string label, Color barColor) {
            if (max <= 0f) max = 1f;
            float t = Mathf.Clamp01(value / max);

            // Track background
            EditorGUI.DrawRect(rect, new Color(0.15f, 0.15f, 0.15f));

            // Fill
            Rect fill = new Rect(rect.x, rect.y, rect.width * t, rect.height);
            EditorGUI.DrawRect(fill, barColor);

            // Subtle glass top highlight
            Rect highlight = new Rect(rect.x, rect.y, rect.width * t, rect.height * 0.45f);
            EditorGUI.DrawRect(highlight, new Color(1, 1, 1, 0.12f));

            // Label
            string text = $"{label}: {value:F1} / {max:F1}";
            EditorGUI.LabelField(rect, text, ProgressBarLabel);
        }

        // Draws an improved box group header.
        // Left accent bar + background + optional centered title.
        public static void DrawBoxHeader(string title, bool centered = false, Color? accentColor = null) {
            bool dark   = EditorGUIUtility.isProSkin;
            Rect r      = EditorGUILayout.GetControlRect(false, 22f);

            // Full background
            Color bg = dark ? new Color(0.20f, 0.20f, 0.20f) : new Color(0.75f, 0.75f, 0.75f);
            EditorGUI.DrawRect(r, bg);

            // Bottom separator line
            EditorGUI.DrawRect(new Rect(r.x, r.yMax - 1f, r.width, 1f),
                dark ? new Color(0.14f, 0.14f, 0.14f) : new Color(0.60f, 0.60f, 0.60f));

            if (centered) {
                // Centered title — no accent bar
                EditorGUI.LabelField(r, title, GroupHeaderCentered);
            } else {
                // Left accent bar
                Color accent = accentColor ?? AccentBlue;
                EditorGUI.DrawRect(new Rect(r.x, r.y, 3f, r.height), accent);

                // Title, indented past bar
                EditorGUI.LabelField(new Rect(r.x + 8f, r.y, r.width - 8f, r.height),
                    title, GroupHeader);
            }
        }

        // Draws a horizontal tab bar and returns the newly selected tab name.
        // Buttons are drawn via GUILayout so they render and respond to clicks.
        // Background and underline are painted on top of the button row afterward.
        public static string DrawTabBar(string[] tabNames, string activeTab, Color? accentColor = null) {
            Color accent = accentColor ?? AccentBlue;
            bool dark    = EditorGUIUtility.isProSkin;

            // Draw buttons first — these handle clicks AND render via GUILayout
            string newActive = activeTab;
            EditorGUILayout.BeginHorizontal();
            for (int t = 0; t < tabNames.Length; t++) {
                bool isActive = tabNames[t] == activeTab;
                GUIStyle style = isActive ? TabActive : TabIdle;
                if (GUILayout.Button(tabNames[t], style, GUILayout.ExpandWidth(true), GUILayout.Height(24f))) {
                    newActive = tabNames[t];
                }
            }
            EditorGUILayout.EndHorizontal();

            // Paint the underline over the active tab using the row rect
            if (Event.current.type == EventType.Repaint) {
                Rect barRect = GUILayoutUtility.GetLastRect();
                float tabW   = barRect.width / tabNames.Length;
                for (int t = 0; t < tabNames.Length; t++) {
                    if (tabNames[t] == activeTab) {
                        Rect ul = new Rect(barRect.x + t * tabW, barRect.yMax - 2f, tabW, 2f);
                        EditorGUI.DrawRect(ul, accent);
                    }
                }
            }

            return newActive;
        }

        // Indents content by a fixed pixel amount.
        // Use inside a using() block.
        public static System.IDisposable Indent(int pixels = 12) {
            return new IndentScope(pixels);
        }

        private class IndentScope : System.IDisposable {
            private readonly int _savedIndent;
            public IndentScope(int pixels) {
                _savedIndent = EditorGUI.indentLevel;
                EditorGUILayout.BeginHorizontal();
                GUILayout.Space(pixels);
                EditorGUILayout.BeginVertical();
            }
            public void Dispose() {
                EditorGUILayout.EndVertical();
                EditorGUILayout.EndHorizontal();
                EditorGUI.indentLevel = _savedIndent;
            }
        }
    }
}
#endif
