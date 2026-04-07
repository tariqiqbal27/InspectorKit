using System;
using UnityEngine;

namespace InspectorKit {

    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = true)]
    public sealed class MinMaxSliderAttribute : PropertyAttribute {
        public float MinLimit   { get; }
        public float MaxLimit   { get; }
        public bool  ShowValues { get; }

        public MinMaxSliderAttribute(float minLimit, float maxLimit, bool showValues = true) {
            MinLimit   = minLimit;
            MaxLimit   = maxLimit;
            ShowValues = showValues;
        }
    }
}
