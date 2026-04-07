// ============================================================
//  InspectorKit — InspectorKitEditor
//  Universal custom editor that applies to ALL MonoBehaviours
//  and ScriptableObjects automatically.
//
//  Handles (cannot be done with PropertyDrawers alone):
//    • [Button]       — method buttons
//    • [FoldoutGroup] — collapsible field groups
//    • [BoxGroup]     — boxed field groups
//    • [ShowIf]       — conditional visibility
//    • [HideIf]       — conditional hiding
//
//  PropertyDrawers handle per-field attributes independently:
//    ReadOnly, MinMaxSlider, ProgressBar, Required, InfoBox,
//    Suffix, Prefix, TagPicker, ScenePicker, LabelText, InlineEditor
// ============================================================
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace InspectorKit.Editor {

    // Apply to all MonoBehaviours (includeAllDerivedTypes = true)
    [CustomEditor(typeof(MonoBehaviour), true)]
    [CanEditMultipleObjects]
    public class InspectorKitMonoEditor : InspectorKitEditor { }

    [CustomEditor(typeof(ScriptableObject), true)]
    [CanEditMultipleObjects]
    public class InspectorKitSOEditor : InspectorKitEditor { }

    // Base editor logic used by both MonoBehaviour and ScriptableObject editors.
    public abstract partial class InspectorKitEditor : UnityEditor.Editor {

        // ── State ──────────────────────────────────────────────
        // Foldout open/closed state per group name (persistent during session)
        private readonly Dictionary<string, bool> _foldoutStates = new();
        // Active tab per group name
        private readonly Dictionary<string, string> _tabStates = new();

        // Cached member info lists (built once per target type)
        private FieldInfo[] _allFields;
        private MethodInfo[] _allMethods;
        private Type _cachedType;

        // ── Lifecycle ──────────────────────────────────────────

        private void EnsureCache() {
            Type t = target.GetType();
            if (_cachedType == t) return;
            _cachedType = t;

            // Collect fields: declared order, all access levels, include inherited
            _allFields = GetFieldsOrdered(t);

            // Collect methods with [Button]
            _allMethods = t.GetMethods(
                BindingFlags.Instance | BindingFlags.Static |
                BindingFlags.Public | BindingFlags.NonPublic);
        }

        public override void OnInspectorGUI() {
            EnsureCache();
            serializedObject.Update();

            // ── Draw the script field (non-editable, like default inspector) ──
            GUI.enabled = false;
            EditorGUILayout.PropertyField(serializedObject.FindProperty("m_Script"));
            GUI.enabled = true;
            EditorGUILayout.Space(2);

            // ── Draw all fields with group / conditional support ──
            DrawFields();

            // ── Draw @Button methods ──────────────────────────────
            DrawButtons();

            serializedObject.ApplyModifiedProperties();
        }

        // ── Field Drawing ──────────────────────────────────────

        private void DrawFields() {
            // ── Scope state ────────────────────────────────────────────────────────
            // Style scopes (evaluated once at Begin, applied until End)
            bool scopeVisible = true;
            bool scopeReadOnly = false;
            bool scopeDisabled = false;
            Color? scopeColor = null;

            // Group scopes (Begin opens the container, End closes it)
            bool inBoxScope = false;
            bool inFoldoutScope = false;
            bool foldoutScopeOpen = true;   // is the current foldout scope expanded?
            bool inHorizScope = false;
            // ─────────────────────────────────────────────────────────────────────

            int i = 0;
            while (i < _allFields.Length) {
                FieldInfo field = _allFields[i];

                // Skip non-serialized fields
                if (!IsSerializedField(field)) { i++; continue; }

                // ══ GROUP SCOPE END (close containers first, End field is OUTSIDE) ══

                if (field.GetCustomAttribute<EndBoxGroupAttribute>() != null && inBoxScope) {
                    EditorGUILayout.EndVertical();
                    EditorGUILayout.Space(2);
                    inBoxScope = false;
                }
                if (field.GetCustomAttribute<EndFoldoutGroupAttribute>() != null && inFoldoutScope) {
                    if (foldoutScopeOpen) EditorGUILayout.Space(2);
                    inFoldoutScope = false;
                    foldoutScopeOpen = true;
                }
                if (field.GetCustomAttribute<EndHorizontalGroupAttribute>() != null && inHorizScope) {
                    EditorGUILayout.EndHorizontal();
                    inHorizScope = false;
                }

                // ══ STYLE SCOPE END ════════════════════════════════════════════════
                if (field.GetCustomAttribute<EndShowIfAttribute>() != null ||
                    field.GetCustomAttribute<EndHideIfAttribute>() != null) scopeVisible = true;
                if (field.GetCustomAttribute<EndReadOnlyAttribute>() != null) scopeReadOnly = false;
                if (field.GetCustomAttribute<EndGUIColorAttribute>() != null) scopeColor = null;
                if (field.GetCustomAttribute<EndDisabledAttribute>() != null) scopeDisabled = false;

                // ══ SCOPE-BASED TAB GROUP (look-ahead, consumes the whole scope) ══
                var beginTabScope = field.GetCustomAttribute<BeginTabGroupAttribute>();
                if (beginTabScope != null) {
                    bool visible = scopeVisible && (!inFoldoutScope || foldoutScopeOpen);
                    if (visible)
                        i = DrawTabGroupScope(beginTabScope.GroupKey, i);
                    else {
                        // Scope is hidden/folded — skip until EndTabGroup
                        i++;
                        while (i < _allFields.Length &&
                               _allFields[i].GetCustomAttribute<EndTabGroupAttribute>() == null)
                            i++;
                    }
                    continue;
                }

                // GROUP SCOPE BEGIN (open containers, Begin field is INSIDE)

                var beginBox = field.GetCustomAttribute<BeginBoxGroupAttribute>();
                if (beginBox != null) {
                    EditorGUILayout.Space(4);
                    if (beginBox.ShowLabel) InspectorKitGUI.DrawBoxHeader(beginBox.Label);
                    EditorGUILayout.BeginVertical(InspectorKitGUI.Box);
                    inBoxScope = true;
                }

                var beginFoldout = field.GetCustomAttribute<BeginFoldoutGroupAttribute>();
                if (beginFoldout != null) {
                    string key = beginFoldout.GroupName;
                    if (!_foldoutStates.ContainsKey(key))
                        _foldoutStates[key] = beginFoldout.DefaultOpen;
                    EditorGUILayout.Space(4);
                    bool isOpen = EditorGUILayout.BeginFoldoutHeaderGroup(_foldoutStates[key], key);
                    EditorGUILayout.EndFoldoutHeaderGroup();
                    _foldoutStates[key] = isOpen;
                    inFoldoutScope = true;
                    foldoutScopeOpen = isOpen;
                }

                if (field.GetCustomAttribute<BeginHorizontalGroupAttribute>() != null) {
                    EditorGUILayout.BeginHorizontal();
                    inHorizScope = true;
                }

                // STYLE SCOPE BEGIN
                var beginShow = field.GetCustomAttribute<BeginShowIfAttribute>();
                if (beginShow != null) {
                    scopeVisible = beginShow.HasCompareValue
                        ? EvaluateEquals(beginShow.ConditionMember, beginShow.CompareValue)
                        : EvaluateCondition(beginShow.ConditionMember);
                }

                var beginHide = field.GetCustomAttribute<BeginHideIfAttribute>();
                if (beginHide != null) {
                    bool cond = beginHide.HasCompareValue
                        ? EvaluateEquals(beginHide.ConditionMember, beginHide.CompareValue)
                        : EvaluateCondition(beginHide.ConditionMember);
                    scopeVisible = !cond;
                }

                if (field.GetCustomAttribute<BeginReadOnlyAttribute>() != null)
                    scopeReadOnly = true;

                var beginColor = field.GetCustomAttribute<BeginGUIColorAttribute>();
                if (beginColor != null) scopeColor = beginColor.Color;

                var beginDisabled = field.GetCustomAttribute<BeginDisabledAttribute>();
                if (beginDisabled != null) {
                    scopeDisabled = string.IsNullOrEmpty(beginDisabled.ConditionMember)
                        || EvaluateCondition(beginDisabled.ConditionMember);
                }

                // FOLDOUT SCOPE: skip fields if folded
                if (inFoldoutScope && !foldoutScopeOpen) { i++; continue; }

                // ══ VISIBILITY SCOPE: skip hidden fields ══════════════════════════
                if (!scopeVisible) { i++; continue; }

                // PUSH GUI STATE
                bool prevEnabled = GUI.enabled;
                Color prevColor = GUI.color;
                if (scopeReadOnly || scopeDisabled) GUI.enabled = false;
                if (scopeColor.HasValue) GUI.color = scopeColor.Value;

                // Indent inside foldout scope
                if (inFoldoutScope) EditorGUI.indentLevel++;

                // LEGACY REPEATED-ATTRIBUTE GROUPS (still supported)
                var tabGrp = field.GetCustomAttribute<TabGroupAttribute>();
                var hGroup = field.GetCustomAttribute<HorizontalGroupAttribute>();
                var foldout = field.GetCustomAttribute<FoldoutGroupAttribute>();
                var box = field.GetCustomAttribute<BoxGroupAttribute>();

                if (tabGrp != null) {
                    i = DrawTabGroup(tabGrp.GroupName, i);
                } else if (hGroup != null) {
                    i = DrawHorizontalGroup(hGroup.GroupName, i);
                } else if (foldout != null) {
                    i = DrawFoldoutGroup(foldout.GroupName, i);
                } else if (box != null) {
                    i = DrawBoxGroup(box.GroupName, i);
                } else {
                    // Normal field: per-field visibility + draw
                    if (EvaluateVisibility(field)) {
                        // Horizontal scope: wrap each field in a vertical so labels stack
                        if (inHorizScope) {
                            GUILayout.BeginVertical();
                            var prop = serializedObject.FindProperty(field.Name);
                            if (prop != null) GUILayout.Label(prop.displayName, EditorStyles.miniLabel);
                        }

                        DrawProperty(field, inHorizScope);

                        if (inHorizScope) GUILayout.EndVertical();
                    }
                    i++;
                }


                // Pop indent
                if (inFoldoutScope) EditorGUI.indentLevel--;

                // ══ RESTORE GUI STATE ═════════════════════════════════════════════
                GUI.enabled = prevEnabled;
                GUI.color = prevColor;
            }

            // Safety: close any unclosed scopes (e.g. EndBoxGroup at end of class)
            if (inHorizScope) EditorGUILayout.EndHorizontal();
            if (inBoxScope) { EditorGUILayout.EndVertical(); EditorGUILayout.Space(2); }
        }

    }
}
#endif