using System;
using UnityEngine;

namespace InspectorKit {

    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = true)]
    public sealed class SuffixAttribute : PropertyAttribute {
        public string Text { get; }

        public SuffixAttribute(string text) {
            Text = text;
        }
    }

    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = true)]
    public sealed class PrefixAttribute : PropertyAttribute {
        public string Text { get; }

        public PrefixAttribute(string text) {
            Text = text;
        }
    }
}
