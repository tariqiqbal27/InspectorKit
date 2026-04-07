#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace InspectorKit.Editor {

    [CustomPropertyDrawer(typeof(MinMaxSliderAttribute))]
    public class MinMaxSliderDrawer : PropertyDrawer {

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label) {
            return EditorGUIUtility.singleLineHeight;
        }

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label) {
            if (property.propertyType != SerializedPropertyType.Vector2) {
                EditorGUI.HelpBox(position,
                    $"[MinMaxSlider] requires a Vector2 field. '{property.name}' is {property.propertyType}.",
                    MessageType.Error);
                return;
            }

            var attr = (MinMaxSliderAttribute)attribute;
            Vector2 value = property.vector2Value;
            float minVal = value.x;
            float maxVal = value.y;

            EditorGUI.BeginProperty(position, label, property);

            // Label
            Rect labelRect  = new Rect(position.x, position.y, EditorGUIUtility.labelWidth, position.height);
            Rect fieldRect  = new Rect(position.x + EditorGUIUtility.labelWidth, position.y,
                position.width - EditorGUIUtility.labelWidth, position.height);

            EditorGUI.LabelField(labelRect, label);

            if (attr.ShowValues) {
                // Layout: [minField] [─────slider─────] [maxField]
                float numW = 48f;
                float gap  = 4f;
                float sliderW = fieldRect.width - numW * 2 - gap * 2;

                Rect minRect    = new Rect(fieldRect.x, fieldRect.y, numW, fieldRect.height);
                Rect sliderRect = new Rect(fieldRect.x + numW + gap, fieldRect.y, sliderW, fieldRect.height);
                Rect maxRect    = new Rect(fieldRect.xMax - numW, fieldRect.y, numW, fieldRect.height);

                minVal = EditorGUI.FloatField(minRect, minVal);
                EditorGUI.MinMaxSlider(sliderRect, ref minVal, ref maxVal, attr.MinLimit, attr.MaxLimit);
                maxVal = EditorGUI.FloatField(maxRect, maxVal);
            } else {
                EditorGUI.MinMaxSlider(fieldRect, ref minVal, ref maxVal, attr.MinLimit, attr.MaxLimit);
            }

            // Clamp
            minVal = Mathf.Clamp(minVal, attr.MinLimit, maxVal);
            maxVal = Mathf.Clamp(maxVal, minVal, attr.MaxLimit);

            property.vector2Value = new Vector2(minVal, maxVal);
            EditorGUI.EndProperty();
        }
    }
}
#endif
