#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace InspectorKit.Editor {

    [CustomPropertyDrawer(typeof(AssetPreviewAttribute))]
    public class AssetPreviewDrawer : PropertyDrawer {

        private const float Padding = 4f;

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label) {
            float baseH = EditorGUI.GetPropertyHeight(property, label, true);
            if (property.propertyType != SerializedPropertyType.ObjectReference) return baseH;
            if (property.objectReferenceValue == null) return baseH;

            var attr = (AssetPreviewAttribute)attribute;
            var preview = AssetPreview.GetAssetPreview(property.objectReferenceValue);
            if (preview == null) return baseH;

            return baseH + attr.PreviewSize + Padding * 2;
        }

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label) {
            EditorGUI.BeginProperty(position, label, property);

            float baseH = EditorGUI.GetPropertyHeight(property, label, true);
            Rect fieldRect = new Rect(position.x, position.y, position.width, baseH);
            EditorGUI.PropertyField(fieldRect, property, label, true);

            if (property.propertyType == SerializedPropertyType.ObjectReference &&
                property.objectReferenceValue != null) {

                var attr    = (AssetPreviewAttribute)attribute;
                var preview = AssetPreview.GetAssetPreview(property.objectReferenceValue);

                if (preview != null) {
                    float previewY = position.y + baseH + Padding;
                    // Center the preview under the field
                    float previewX = position.x + EditorGUIUtility.labelWidth;
                    Rect previewRect = new Rect(previewX, previewY, attr.PreviewSize, attr.PreviewSize);
                    GUI.DrawTexture(previewRect, preview, ScaleMode.ScaleToFit);
                }
            }

            EditorGUI.EndProperty();
        }
    }
}
#endif
