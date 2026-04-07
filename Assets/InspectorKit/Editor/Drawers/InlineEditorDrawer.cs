#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace InspectorKit.Editor {

    // Pass-through drawer. InlineEditor is handled by InspectorKitEditor.DrawProperty()
    // to avoid the Unity one-PropertyDrawer-per-field limitation.
    // This drawer exists only to prevent Unity from complaining about a missing drawer.
    [CustomPropertyDrawer(typeof(InlineEditorAttribute))]
    public class InlineEditorDrawer : PropertyDrawer {

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label) {
            return EditorGUI.GetPropertyHeight(property, label, true);
        }

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label) {
            EditorGUI.PropertyField(position, property, label, true);
        }
    }
}
#endif
