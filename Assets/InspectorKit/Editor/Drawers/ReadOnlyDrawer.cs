#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace InspectorKit.Editor {

    [CustomPropertyDrawer(typeof(ReadOnlyAttribute))]
    public class ReadOnlyDrawer : PropertyDrawer {

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label) {
            return EditorGUI.GetPropertyHeight(property, label, true);
        }

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label) {
            var attr = (ReadOnlyAttribute)attribute;

            // Override tooltip with reason if provided
            if (!string.IsNullOrEmpty(attr.Reason)) {
                label.tooltip = attr.Reason;
            }

            using (new EditorGUI.DisabledGroupScope(true)) {
                EditorGUI.PropertyField(position, property, label, true);
            }
        }
    }
}
#endif
