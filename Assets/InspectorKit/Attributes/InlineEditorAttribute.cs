using System;
using UnityEngine;

namespace InspectorKit {

    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = true)]
    public sealed class InlineEditorAttribute : PropertyAttribute {
        public bool ExpandByDefault { get; }

        public InlineEditorAttribute(bool expandByDefault = true) {
            ExpandByDefault = expandByDefault;
        }
    }
}
