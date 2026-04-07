#if UNITY_EDITOR
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace InspectorKit.Editor {

    public partial class InspectorKitEditor {

        private int DrawHorizontalGroup(string groupName, int startIndex) {
            int i = startIndex;
            EditorGUILayout.BeginHorizontal();
            while (i < _allFields.Length) {
                var f = _allFields[i];
                if (!IsSerializedField(f)) { i++; continue; }
                var hg = f.GetCustomAttribute<HorizontalGroupAttribute>();
                if (hg == null || hg.GroupName != groupName) break;
                if (EvaluateVisibility(f)) {
                    if (hg.Width > 0)
                        GUILayout.BeginVertical(GUILayout.Width(hg.Width));
                    else
                        GUILayout.BeginVertical();

                    var prop = serializedObject.FindProperty(f.Name);
                    if (prop != null) GUILayout.Label(prop.displayName, EditorStyles.miniLabel);

                    DrawProperty(f, true);
                    GUILayout.EndVertical();
                }
                i++;
            }
            EditorGUILayout.EndHorizontal();
            return i;
        }

        private int DrawFoldoutGroup(string groupName, int startIndex) {
            // Initialise foldout state
            if (!_foldoutStates.ContainsKey(groupName)) {
                var attr = _allFields[startIndex].GetCustomAttribute<FoldoutGroupAttribute>();
                _foldoutStates[groupName] = attr?.DefaultOpen ?? true;
            }

            // Header
            EditorGUILayout.Space(4);
            bool isOpen = EditorGUILayout.BeginFoldoutHeaderGroup(
                _foldoutStates[groupName], groupName);
            _foldoutStates[groupName] = isOpen;
            EditorGUILayout.EndFoldoutHeaderGroup();

            // Draw all consecutive fields sharing this group name
            int i = startIndex;
            while (i < _allFields.Length) {
                var f = _allFields[i];
                if (!IsSerializedField(f)) { i++; continue; }
                var fg = f.GetCustomAttribute<FoldoutGroupAttribute>();
                if (fg == null || fg.GroupName != groupName) break;

                if (isOpen) {
                    if (EvaluateVisibility(f)) {
                        using (InspectorKitGUI.Indent()) {
                            DrawProperty(f);
                        }
                    }
                }
                i++;
            }

            if (isOpen) EditorGUILayout.Space(2);
            return i;
        }

        private int DrawBoxGroup(string groupName, int startIndex) {
            EditorGUILayout.Space(4);

            var firstAttr = _allFields[startIndex].GetCustomAttribute<BoxGroupAttribute>();
            if (firstAttr?.ShowLabel == true) {
                InspectorKitGUI.DrawBoxHeader(groupName, firstAttr.CenterTitle);
            }

            EditorGUILayout.BeginVertical(InspectorKitGUI.Box);

            int i = startIndex;
            while (i < _allFields.Length) {
                var f = _allFields[i];
                if (!IsSerializedField(f)) { i++; continue; }
                var bg = f.GetCustomAttribute<BoxGroupAttribute>();
                if (bg == null || bg.GroupName != groupName) break;

                if (EvaluateVisibility(f)) DrawProperty(f);
                i++;
            }

            EditorGUILayout.EndVertical();
            EditorGUILayout.Space(2);
            return i;
        }

        // Tab Group

        /// <summary>
        /// Draws a [TabGroup] block: collects all consecutive fields sharing
        /// <paramref name="groupName"/>, groups them by tab name, draws a tab bar,
        /// then draws only the fields belonging to the active tab.
        /// </summary>
        private int DrawTabGroup(string groupName, int startIndex) {
            // 1. Collect tab names (in first-seen order) and their fields
            var tabOrder = new List<string>();
            var tabFields = new Dictionary<string, List<FieldInfo>>();

            int i = startIndex;
            while (i < _allFields.Length) {
                FieldInfo f = _allFields[i];
                if (!IsSerializedField(f)) { i++; continue; }
                var tg = f.GetCustomAttribute<TabGroupAttribute>();
                if (tg == null || tg.GroupName != groupName) break;

                if (!tabFields.ContainsKey(tg.TabName)) {
                    tabFields[tg.TabName] = new List<FieldInfo>();
                    tabOrder.Add(tg.TabName);
                }
                tabFields[tg.TabName].Add(f);
                i++;
            }

            if (tabOrder.Count == 0) return i;

            // 2. Initialise & resolve active tab
            if (!_tabStates.ContainsKey(groupName))
                _tabStates[groupName] = tabOrder[0];
            string active = _tabStates[groupName];
            if (!tabFields.ContainsKey(active)) active = tabOrder[0];

            // 3. Tab bar
            EditorGUILayout.Space(4);
            string newActive = InspectorKitGUI.DrawTabBar(tabOrder.ToArray(), active);
            _tabStates[groupName] = newActive;

            // 4. Active-tab fields in a box
            EditorGUILayout.BeginVertical(InspectorKitGUI.Box);
            foreach (FieldInfo f in tabFields[newActive]) {
                if (EvaluateVisibility(f)) DrawProperty(f);
            }
            EditorGUILayout.EndVertical();
            EditorGUILayout.Space(2);

            return i;
        }

        /// <summary>
        /// Draws a scope-based [BeginTabGroup] / [Tab] / [EndTabGroup] block.
        ///
        /// The first field (at <paramref name="startIndex"/>) typically carries BOTH
        /// [BeginTabGroup] and [Tab("FirstTabName")] — so scanning starts from that
        /// field, not startIndex+1.  After detecting a [Tab] the logic falls through so
        /// the tagged field is also added as the first field of that tab.
        ///
        /// Returns the index of the [EndTabGroup] field so the main loop draws it
        /// normally (outside the group), or past-the-end if no EndTabGroup was found.
        /// </summary>
        private int DrawTabGroupScope(string groupKey, int startIndex) {
            var tabOrder = new List<string>();
            var tabFields = new Dictionary<string, List<FieldInfo>>();
            string currentTab = null;

            // Start from startIndex: the [BeginTabGroup] field usually also carries
            // the first [Tab("...")] — we must not skip it.
            int i = startIndex;
            while (i < _allFields.Length) {
                FieldInfo f = _allFields[i];

                // [EndTabGroup] — stop; drawn outside the group by the main loop
                if (f.GetCustomAttribute<EndTabGroupAttribute>() != null) break;

                // [Tab("name")] — switch active tab.
                // Do NOT continue: the field that carries [Tab] is also the first
                // field of that tab (e.g. [Tab("Combat")] public float damage).
                var tabMarker = f.GetCustomAttribute<TabAttribute>();
                if (tabMarker != null) {
                    currentTab = tabMarker.TabName;
                    if (!tabFields.ContainsKey(currentTab)) {
                        tabFields[currentTab] = new List<FieldInfo>();
                        tabOrder.Add(currentTab);
                    }
                    // fall through → field is also added to the tab below
                }

                // Add to the active tab (skip pre-Tab fields and non-serialized markers)
                if (IsSerializedField(f) && currentTab != null)
                    tabFields[currentTab].Add(f);

                i++;
            }

            if (tabOrder.Count == 0) return i;


            // Initialise & resolve active tab
            if (!_tabStates.ContainsKey(groupKey))
                _tabStates[groupKey] = tabOrder[0];
            string active = _tabStates[groupKey];
            if (!tabFields.ContainsKey(active)) active = tabOrder[0];

            // Tab bar
            EditorGUILayout.Space(4);
            string newActive = InspectorKitGUI.DrawTabBar(tabOrder.ToArray(), active);
            _tabStates[groupKey] = newActive;

            // Active-tab fields in a box
            EditorGUILayout.BeginVertical(InspectorKitGUI.Box);
            if (tabFields.TryGetValue(newActive, out var fields)) {
                foreach (FieldInfo f in fields) {
                    if (EvaluateVisibility(f)) DrawProperty(f);
                }
            }
            EditorGUILayout.EndVertical();
            EditorGUILayout.Space(2);

            return i; // points at [EndTabGroup] field (or past end)
        }
    }
}
#endif