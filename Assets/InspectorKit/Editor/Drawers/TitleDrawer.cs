#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace InspectorKit.Editor {

    // Draws a bold title + optional subtitle + separator line above a field.
    // The field itself is drawn normally below the title.
    [CustomPropertyDrawer(typeof(TitleAttribute))]
    public class TitleDrawer : DecoratorDrawer {

        private const float TitleHeight    = 22f;
        private const float SubtitleHeight = 16f;
        private const float LineHeight     = 2f;
        private const float Spacing        = 4f;

        public override float GetHeight() {
            var attr    = (TitleAttribute)attribute;
            float extra = TitleHeight + Spacing;
            if (!string.IsNullOrEmpty(attr.Subtitle)) extra += SubtitleHeight;
            if (attr.Line) extra += LineHeight + Spacing;
            return extra;
        }

        public override void OnGUI(Rect position) {
            var attr = (TitleAttribute)attribute;

            float y = position.y;

            // Title
            var titleStyle = new GUIStyle(EditorStyles.boldLabel) {
                fontSize  = 13,
                alignment = TextAnchor.LowerLeft
            };
            EditorGUI.LabelField(new Rect(position.x, y, position.width, TitleHeight),
                attr.Title, titleStyle);
            y += TitleHeight;

            // Subtitle
            if (!string.IsNullOrEmpty(attr.Subtitle)) {
                var subStyle = new GUIStyle(EditorStyles.miniLabel) {
                    normal = { textColor = new Color(0.6f, 0.6f, 0.6f) }
                };
                EditorGUI.LabelField(new Rect(position.x, y, position.width, SubtitleHeight),
                    attr.Subtitle, subStyle);
                y += SubtitleHeight;
            }

            // Separator line
            if (attr.Line) {
                EditorGUI.DrawRect(new Rect(position.x, y, position.width, 1f),
                    new Color(0.35f, 0.35f, 0.35f, 0.8f));
                // y += LineHeight + Spacing;
            }
        }
    }
}
#endif
