#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace InspectorKit.Editor {

    [CustomPropertyDrawer(typeof(ScenePickerAttribute))]
    public class ScenePickerDrawer : PropertyDrawer {

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label) {
            return EditorGUIUtility.singleLineHeight;
        }

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label) {
            if (property.propertyType != SerializedPropertyType.String) {
                EditorGUI.HelpBox(position,
                    $"[ScenePicker] requires a string field. '{property.name}' is {property.propertyType}.",
                    MessageType.Error);
                return;
            }

            EditorGUI.BeginProperty(position, label, property);

            // Build scene name list from Build Settings
            var sceneNames = new List<string> { "(None)" };
            foreach (var scene in EditorBuildSettings.scenes) {
                if (!scene.enabled) continue;
                string name = System.IO.Path.GetFileNameWithoutExtension(scene.path);
                sceneNames.Add(name);
            }

            string current = property.stringValue;
            int currentIndex = sceneNames.IndexOf(current);
            if (currentIndex < 0) currentIndex = 0;

            // Split rect into label + field
            Rect labelRect = new Rect(position.x, position.y, EditorGUIUtility.labelWidth, position.height);
            Rect popupRect = new Rect(position.x + EditorGUIUtility.labelWidth, position.y,
                position.width - EditorGUIUtility.labelWidth, position.height);

            EditorGUI.LabelField(labelRect, label);

            int selected = EditorGUI.Popup(popupRect, currentIndex, sceneNames.ToArray());
            property.stringValue = selected == 0 ? string.Empty : sceneNames[selected];

            // Warn if selected scene not in build settings
            if (!string.IsNullOrEmpty(property.stringValue) &&
                !sceneNames.Contains(property.stringValue)) {
                GUI.color = Color.yellow;
                EditorGUI.LabelField(popupRect, $"⚠ '{property.stringValue}' not in Build Settings");
                GUI.color = Color.white;
            }

            EditorGUI.EndProperty();
        }
    }
}
#endif
