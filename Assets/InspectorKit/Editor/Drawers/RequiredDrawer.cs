#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace InspectorKit.Editor {

    // Pass-through drawer. Required validation is handled by InspectorKitEditor.DrawProperty()
    // to allow stacking with other attributes like [BoxGroup] and [InlineEditor].
    [CustomPropertyDrawer(typeof(RequiredAttribute))]
    public class RequiredDrawer : PropertyDrawer {

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label) {
            return EditorGUI.GetPropertyHeight(property, label, true);
        }

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label) {
            EditorGUI.PropertyField(position, property, label, true);
        }
    }
}
#endif
