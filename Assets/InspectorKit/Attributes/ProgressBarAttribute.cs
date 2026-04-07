using System;
using UnityEngine;

namespace InspectorKit {

    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = true)]
    public sealed class ProgressBarAttribute : PropertyAttribute {
        public string Label        { get; }
        public float  MinValue     { get; }
        public float  MaxValue     { get; }
        public string MaxFieldName { get; }  // alternative: read max from another field
        public float  R            { get; }
        public float  G            { get; }
        public float  B            { get; }

        public ProgressBarAttribute(string label, float minValue, float maxValue,
            float r = 0.2f, float g = 0.7f, float b = 1f) {
            Label        = label;
            MinValue     = minValue;
            MaxValue     = maxValue;
            MaxFieldName = null;
            R = r; G = g; B = b;
        }

        public ProgressBarAttribute(string label, float minValue, string maxFieldName,
            float r = 0.2f, float g = 0.7f, float b = 1f) {
            Label        = label;
            MinValue     = minValue;
            MaxValue     = -1f; // sentinel
            MaxFieldName = maxFieldName;
            R = r; G = g; B = b;
        }
    }
}
