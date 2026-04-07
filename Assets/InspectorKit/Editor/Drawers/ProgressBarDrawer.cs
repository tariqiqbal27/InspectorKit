#if UNITY_EDITOR
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace InspectorKit.Editor {

    [CustomPropertyDrawer(typeof(ProgressBarAttribute))]
    public class ProgressBarDrawer : PropertyDrawer {

        private const float BarHeight = 20f;

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label) {
            return BarHeight;
        }

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label) {
            if (property.propertyType != SerializedPropertyType.Float &&
                property.propertyType != SerializedPropertyType.Integer) {
                EditorGUI.HelpBox(position,
                    $"[ProgressBar] requires float or int. '{property.name}' is {property.propertyType}.",
                    MessageType.Error);
                return;
            }

            var attr = (ProgressBarAttribute)attribute;

            float value = property.propertyType == SerializedPropertyType.Float
                ? property.floatValue
                : property.intValue;

            float max = attr.MaxValue;

            // Resolve dynamic max from sibling field
            if (!string.IsNullOrEmpty(attr.MaxFieldName)) {
                max = ResolveMaxField(property, attr.MaxFieldName, max);
            }

            var barColor = new Color(attr.R, attr.G, attr.B, 1f);
            InspectorKitGUI.DrawProgressBar(position, value, max, attr.Label, barColor);
        }

        private float ResolveMaxField(SerializedProperty property, string fieldName, float fallback) {
            var parent = property.serializedObject.targetObject;
            if (parent == null) return fallback;

            var fi = parent.GetType().GetField(fieldName,
                BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            if (fi == null) return fallback;

            object val = fi.GetValue(parent);
            if (val is float f) return f;
            if (val is int   i) return i;
            return fallback;
        }
    }
}
#endif
