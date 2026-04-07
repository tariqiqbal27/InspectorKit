#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace InspectorKit.Editor {

    [CustomPropertyDrawer(typeof(LabelTextAttribute))]
    public class LabelTextDrawer : PropertyDrawer {

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label) {
            // Pass modified label height through
            return EditorGUI.GetPropertyHeight(property,
                new GUIContent(((LabelTextAttribute)attribute).Text), true);
        }

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label) {
            var attr = (LabelTextAttribute)attribute;
            label.text = attr.Text;
            EditorGUI.PropertyField(position, property, label, true);
        }
    }
}
#endif
