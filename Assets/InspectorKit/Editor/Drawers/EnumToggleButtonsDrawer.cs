#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace InspectorKit.Editor {

    [CustomPropertyDrawer(typeof(EnumToggleButtonsAttribute))]
    public class EnumToggleButtonsDrawer : PropertyDrawer {

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label) {
            return EditorGUIUtility.singleLineHeight;
        }

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label) {
            if (property.propertyType != SerializedPropertyType.Enum) {
                EditorGUI.HelpBox(position, "[EnumToggleButtons] requires an enum field.", MessageType.Error);
                return;
            }

            EditorGUI.BeginProperty(position, label, property);

            // Label
            Rect labelRect   = new Rect(position.x, position.y, EditorGUIUtility.labelWidth, position.height);
            Rect buttonsRect = new Rect(position.x + EditorGUIUtility.labelWidth, position.y,
                                        position.width - EditorGUIUtility.labelWidth, position.height);

            EditorGUI.LabelField(labelRect, label);

            string[] names   = property.enumDisplayNames;
            float    btnW    = buttonsRect.width / names.Length;

            for (int i = 0; i < names.Length; i++) {
                Rect btnRect = new Rect(buttonsRect.x + i * btnW, buttonsRect.y, btnW, buttonsRect.height);
                bool active  = property.enumValueIndex == i;

                GUIStyle style = i == 0               ? EditorStyles.miniButtonLeft  :
                                 i == names.Length - 1 ? EditorStyles.miniButtonRight :
                                                          EditorStyles.miniButtonMid;

                if (GUI.Toggle(btnRect, active, names[i], style) && !active) {
                    property.enumValueIndex = i;
                }
            }

            EditorGUI.EndProperty();
        }
    }
}
#endif
