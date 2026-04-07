#if UNITY_EDITOR
using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace InspectorKit.Editor {

    public partial class InspectorKitEditor {

        // Button Drawing

        private void DrawButtons() {
            bool anyButton = false;

            foreach (var method in _allMethods) {
                var attr = method.GetCustomAttribute<ButtonAttribute>();
                if (attr == null) continue;

                if (!anyButton) {
                    InspectorKitGUI.DrawSeparator();
                    anyButton = true;
                }

                string label = attr.Label ?? ObjectNames.NicifyVariableName(method.Name);
                GUIStyle style = attr.Size switch {
                    ButtonSize.Small => InspectorKitGUI.ButtonSmall,
                    ButtonSize.Large => InspectorKitGUI.ButtonLarge,
                    _                => InspectorKitGUI.ButtonNormal
                };

                // Warn if method has required parameters
                var parameters = method.GetParameters();
                bool hasParams = parameters.Length > 0;

                using (new EditorGUI.DisabledGroupScope(hasParams)) {
                    if (hasParams) label += " (needs parameters)";

                    if (GUILayout.Button(label, style)) {
                        // Support Undo for non-static methods only
                        if (!method.IsStatic) {
                            Undo.RecordObject(target, $"Button: {method.Name}");
                        }

                        try {
                            method.Invoke(method.IsStatic ? null : target, null);
                        } catch (Exception ex) {
                            Debug.LogError($"[InspectorKit] Button '{method.Name}' threw: {ex.InnerException ?? ex}");
                        }

                        if (!method.IsStatic) {
                            EditorUtility.SetDirty(target);
                        }
                    }
                }
            }
        }
    }
}
#endif
