#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace InspectorKit.Editor {

    public partial class InspectorKitEditor {

        private readonly Dictionary<int, UnityEditor.Editor> _inlineEditors = new();
        private readonly Dictionary<string, bool> _inlineFoldouts = new();

        private void DrawProperty(FieldInfo field, bool hideLabel = false) {
            var prop = serializedObject.FindProperty(field.Name);
            if (prop == null) return;

            // [Title] is handled by TitleDrawer (PropertyDrawer)


            // [InfoBox] — drawn before the field
            foreach (var infoAttr in field.GetCustomAttributes<InfoBoxAttribute>()) {
                if (EvaluateCondition(infoAttr.ConditionName)) {
                    InspectorKitGUI.DrawInfoBox(infoAttr.Message, infoAttr.BoxType);
                }
            }

            // [GUIColor] — tint the field row
            var colorAttr = field.GetCustomAttribute<GUIColorAttribute>();
            if (colorAttr != null) GUI.color = colorAttr.Color;

            // [Required] — red error if Object ref is null
            var reqAttr = field.GetCustomAttribute<RequiredAttribute>();
            bool isEmptyRequired = reqAttr != null &&
                prop.propertyType == SerializedPropertyType.ObjectReference &&
                prop.objectReferenceValue == null;

            if (isEmptyRequired) {
                EditorGUILayout.HelpBox(reqAttr.GetMessage(prop.displayName), MessageType.Error);
                GUI.backgroundColor = new Color(1f, 0.5f, 0.5f);
            }

            // [ValidateInput] — run validator, show error before drawing
            var validateAttr = field.GetCustomAttribute<ValidateInputAttribute>();
            if (validateAttr != null) {
                bool valid = RunValidator(validateAttr.MethodName, field, prop);
                if (!valid) EditorGUILayout.HelpBox(validateAttr.ErrorMessage, MessageType.Error);
            }

            // [Dropdown] custom popup 
            var dropAttr = field.GetCustomAttribute<DropdownAttribute>();
            var searchAttr = field.GetCustomAttribute<SearchableAttribute>();

            if (dropAttr != null) {
                DrawDropdown(field, prop, dropAttr, hideLabel);
            } else if (searchAttr != null && prop.isArray && prop.propertyType != SerializedPropertyType.String) {
                // Snapshot value before draw for OnValueChanged
                object prevValue = GetSerializedValue(prop);

                var drawer = new SearchableDrawer();
                float height = drawer.GetPropertyHeight(prop, hideLabel ? GUIContent.none : new GUIContent(prop.displayName));
                Rect rect = EditorGUILayout.GetControlRect(true, height);
                drawer.OnGUI(rect, prop, hideLabel ? GUIContent.none : new GUIContent(prop.displayName));

                // [OnValueChanged] — invoke callback if value changed
                var ovcAttr = field.GetCustomAttribute<OnValueChangedAttribute>();
                if (ovcAttr != null) {
                    serializedObject.ApplyModifiedPropertiesWithoutUndo();
                    object newValue = GetSerializedValue(prop);
                    if (!Equals(prevValue, newValue)) InvokeCallback(ovcAttr.MethodName);
                }
            } else {
                // Snapshot value before draw for OnValueChanged
                object prevValue = GetSerializedValue(prop);

                // Draw the property field
                EditorGUILayout.PropertyField(prop, hideLabel ? GUIContent.none : new GUIContent(prop.displayName), true);

                // [OnValueChanged] — invoke callback if value changed
                var ovcAttr = field.GetCustomAttribute<OnValueChangedAttribute>();
                if (ovcAttr != null) {
                    serializedObject.ApplyModifiedPropertiesWithoutUndo();
                    object newValue = GetSerializedValue(prop);
                    if (!Equals(prevValue, newValue)) {
                        InvokeCallback(ovcAttr.MethodName);
                    }
                }
            }

            if (isEmptyRequired) GUI.backgroundColor = Color.white;
            if (colorAttr != null) GUI.color = Color.white;

            // [InlineEditor] — tight embedded inspector, no extra indent
            var inlineAttr = field.GetCustomAttribute<InlineEditorAttribute>();
            if (inlineAttr != null &&
                prop.propertyType == SerializedPropertyType.ObjectReference &&
                prop.objectReferenceValue != null) {

                string key = prop.propertyPath + "_il";
                if (!_inlineFoldouts.ContainsKey(key))
                    _inlineFoldouts[key] = inlineAttr.ExpandByDefault;

                _inlineFoldouts[key] = EditorGUILayout.Foldout(
                    _inlineFoldouts[key], $"  {prop.objectReferenceValue.name}", true);

                if (_inlineFoldouts[key]) {
                    int id = prop.objectReferenceValue.GetInstanceID();
                    if (!_inlineEditors.TryGetValue(id, out var ed) || ed == null) {
                        ed = CreateEditor(prop.objectReferenceValue);
                        _inlineEditors[id] = ed;
                    }

                    Rect boxStart = EditorGUILayout.BeginVertical();
                    Color borderCol = new Color(0.3f, 0.3f, 0.3f, 0.5f);
                    EditorGUI.DrawRect(new Rect(boxStart.x, boxStart.y, 2f, 1f), borderCol);
                    GUILayout.Space(2);
                    ed.OnInspectorGUI();
                    GUILayout.Space(2);
                    EditorGUILayout.EndVertical();
                }
            }
        }

        // Dropdown drawing

        private void DrawDropdown(FieldInfo field, SerializedProperty prop, DropdownAttribute attr, bool hideLabel) {
            // Fetch options from the member
            var options = FetchDropdownOptions(attr.MemberName);
            if (options == null || options.Count == 0) {
                EditorGUILayout.PropertyField(prop, true);
                EditorGUILayout.HelpBox(
                    $"[Dropdown] '{attr.MemberName}' returned no values.", MessageType.Warning);
                return;
            }

            // Find current index
            string currentStr = prop.propertyType == SerializedPropertyType.String
                ? prop.stringValue
                : prop.intValue.ToString();

            string[] labels = new string[options.Count];
            int selected = 0;
            for (int k = 0; k < options.Count; k++) {
                labels[k] = options[k].ToString();
                if (labels[k] == currentStr) selected = k;
            }

            EditorGUI.BeginChangeCheck();
            int newIdx = hideLabel
                ? EditorGUILayout.Popup(selected, labels)
                : EditorGUILayout.Popup(ObjectNames.NicifyVariableName(field.Name), selected, labels);
            if (EditorGUI.EndChangeCheck()) {
                if (prop.propertyType == SerializedPropertyType.String)
                    prop.stringValue = labels[newIdx];
                else
                    prop.intValue = newIdx;

                var ovcAttr = field.GetCustomAttribute<OnValueChangedAttribute>();
                if (ovcAttr != null) InvokeCallback(ovcAttr.MethodName);
            }
        }

        private List<object> FetchDropdownOptions(string memberName) {
            Type t = target.GetType();
            const BindingFlags flags = BindingFlags.Instance | BindingFlags.Static |
                                       BindingFlags.Public | BindingFlags.NonPublic;

            object raw = null;
            var mi = t.GetMethod(memberName, flags);
            if (mi != null && mi.GetParameters().Length == 0) raw = mi.Invoke(mi.IsStatic ? null : target, null);

            if (raw == null) {
                var pi = t.GetProperty(memberName, flags);
                if (pi != null) raw = pi.GetValue(target);
            }

            if (raw == null) return null;

            var result = new List<object>();
            if (raw is System.Collections.IEnumerable enumerable) {
                foreach (var item in enumerable) result.Add(item);
            }
            return result;
        }
    }
}
#endif