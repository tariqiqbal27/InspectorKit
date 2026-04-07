using System;

namespace InspectorKit {

    public enum ButtonSize { Small, Normal, Large }

    [AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
    public sealed class ButtonAttribute : Attribute {
        public string Label    { get; }
        public ButtonSize Size { get; }

        public ButtonAttribute(ButtonSize size = ButtonSize.Normal) {
            Label = null;
            Size  = size;
        }

        public ButtonAttribute(string label, ButtonSize size = ButtonSize.Normal) {
            Label = label;
            Size  = size;
        }
    }
}
