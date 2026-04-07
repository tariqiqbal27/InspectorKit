#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace InspectorKit.Editor {

    // Handles both [Suffix] and [Prefix] attributes.
    // Draws the field normally but appends/prepends a small unit label.
    [CustomPropertyDrawer(typeof(SuffixAttribute))]
    [CustomPropertyDrawer(typeof(PrefixAttribute))]
    public class SuffixPrefixDrawer : PropertyDrawer {

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label) {
            return EditorGUI.GetPropertyHeight(property, label, true);
        }

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label) {
            EditorGUI.BeginProperty(position, label, property);

            string suffixText = null, prefixText = null;

            if (attribute is SuffixAttribute sa) suffixText = sa.Text;
            if (attribute is PrefixAttribute pa) prefixText = pa.Text;

            // Calculate label width
            float labelW = EditorGUIUtility.labelWidth;
            Rect labelRect = new Rect(position.x, position.y, labelW, position.height);
            Rect valueRect = new Rect(position.x + labelW, position.y,
                position.width - labelW, position.height);

            EditorGUI.LabelField(labelRect, label);

            // Prefix — draw small label before the field
            Rect fieldRect = valueRect;
            if (!string.IsNullOrEmpty(prefixText)) {
                GUIContent prefixContent = new GUIContent(prefixText);
                float prefixW = EditorStyles.miniLabel.CalcSize(prefixContent).x + 4f;
                Rect prefixRect = new Rect(valueRect.x, valueRect.y, prefixW, valueRect.height);
                fieldRect = new Rect(valueRect.x + prefixW, valueRect.y,
                    valueRect.width - prefixW, valueRect.height);
                GUI.Label(prefixRect, prefixText, EditorStyles.miniLabel);
            }

            // Suffix — reserve space on the right
            if (!string.IsNullOrEmpty(suffixText)) {
                GUIContent suffixContent = new GUIContent(suffixText);
                float suffixW = EditorStyles.miniLabel.CalcSize(suffixContent).x + 4f;
                Rect suffixRect = new Rect(fieldRect.xMax - suffixW, fieldRect.y,
                    suffixW, fieldRect.height);
                fieldRect.width -= suffixW;
                EditorGUI.PropertyField(fieldRect, property, GUIContent.none, true);
                GUI.Label(suffixRect, suffixText, EditorStyles.miniLabel);
            } else {
                EditorGUI.PropertyField(fieldRect, property, GUIContent.none, true);
            }

            EditorGUI.EndProperty();
        }
    }
}
#endif
