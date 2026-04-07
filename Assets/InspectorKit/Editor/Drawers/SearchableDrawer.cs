#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace InspectorKit.Editor {

    // Draws a search bar above an array/list field and hides non-matching elements.
    // The search is live and case-insensitive, matching on element names or ToString().
    [CustomPropertyDrawer(typeof(SearchableAttribute))]
    public class SearchableDrawer : PropertyDrawer {

        private static readonly Dictionary<string, string> _filters = new();

        private const float SearchBarH = 20f;
        private const float Padding    = 2f;

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label) {
            if (!property.isArray || property.propertyType == SerializedPropertyType.String) return EditorGUI.GetPropertyHeight(property, label, true);

            string filter = GetFilter(property.propertyPath);
            float total = SearchBarH + Padding;

            // Foldout header
            total += EditorGUIUtility.singleLineHeight;
            if (!property.isExpanded) return total;
            total += 2f;

            // Array size field
            total += EditorGUIUtility.singleLineHeight + 2f;

            for (int i = 0; i < property.arraySize; i++) {
                var elem = property.GetArrayElementAtIndex(i);
                if (!MatchesFilter(elem, filter)) continue;
                total += EditorGUI.GetPropertyHeight(elem, true) + 2f;
            }

            return total;
        }

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label) {
            if (!property.isArray || property.propertyType == SerializedPropertyType.String) {
                EditorGUI.PropertyField(position, property, label, true);
                return;
            }

            EditorGUI.BeginProperty(position, label, property);

            float y = position.y;

            // Search bar
            Rect searchRect = new Rect(position.x, y, position.width, SearchBarH);
            string key    = property.propertyPath;
            string filter = GetFilter(key);

            EditorGUI.BeginChangeCheck();
            GUI.SetNextControlName("SearchField_" + key);
            filter = EditorGUI.TextField(searchRect,
                new GUIContent("🔍 Filter"), filter, EditorStyles.toolbarSearchField);
            if (EditorGUI.EndChangeCheck()) SetFilter(key, filter);
            y += SearchBarH + Padding;

            // Foldout header
            Rect foldRect = new Rect(position.x, y, position.width, EditorGUIUtility.singleLineHeight);
            property.isExpanded = EditorGUI.Foldout(foldRect, property.isExpanded,
                $"{label.text}  [{property.arraySize}]", true);
            y += EditorGUIUtility.singleLineHeight + 2f;

            if (!property.isExpanded) { EditorGUI.EndProperty(); return; }

            EditorGUI.indentLevel++;

            // Array size
            Rect sizeRect = new Rect(position.x, y, position.width, EditorGUIUtility.singleLineHeight);
            property.arraySize = EditorGUI.IntField(sizeRect, "Size", property.arraySize);
            y += EditorGUIUtility.singleLineHeight + 2f;

            // Elements
            for (int i = 0; i < property.arraySize; i++) {
                var elem = property.GetArrayElementAtIndex(i);
                if (!MatchesFilter(elem, filter)) continue;

                float elemH = EditorGUI.GetPropertyHeight(elem, true);
                EditorGUI.PropertyField(new Rect(position.x, y, position.width, elemH), elem, true);
                y += elemH + 2f;
            }

            EditorGUI.indentLevel--;
            EditorGUI.EndProperty();
        }

        private string GetFilter(string path) =>
            _filters.TryGetValue(path, out var f) ? f : "";

        private void SetFilter(string path, string value) => _filters[path] = value;

        private static bool MatchesFilter(SerializedProperty elem, string filter) {
            if (string.IsNullOrEmpty(filter)) return true;
            string f = filter.ToLower();

            // Match on displayName
            if (elem.displayName.ToLower().Contains(f)) return true;

            // Match on string value
            if (elem.propertyType == SerializedPropertyType.String &&
                elem.stringValue.ToLower().Contains(f)) return true;

            // Match on object name
            if (elem.propertyType == SerializedPropertyType.ObjectReference &&
                elem.objectReferenceValue != null &&
                elem.objectReferenceValue.name.ToLower().Contains(f)) return true;

            // Deep check on struct fields
            if (elem.hasVisibleChildren && elem.propertyType != SerializedPropertyType.String) {
                var child = elem.Copy();
                var end = child.GetEndProperty();
                while (child.NextVisible(true) && !SerializedProperty.EqualContents(child, end)) {
                    if (child.propertyType == SerializedPropertyType.String && child.stringValue.ToLower().Contains(f)) return true;
                    if (child.propertyType == SerializedPropertyType.ObjectReference && child.objectReferenceValue != null && child.objectReferenceValue.name.ToLower().Contains(f)) return true;
                }
            }

            return false;
        }
    }
}
#endif
