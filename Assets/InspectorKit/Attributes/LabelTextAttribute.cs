using System;
using UnityEngine;

namespace InspectorKit {

    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = true)]
    public sealed class LabelTextAttribute : PropertyAttribute {
        public string Text { get; }

        public LabelTextAttribute(string text) {
            Text = text;
        }
    }
}
