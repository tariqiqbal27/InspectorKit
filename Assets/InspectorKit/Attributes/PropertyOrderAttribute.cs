using System;
using UnityEngine;

namespace InspectorKit {

    [AttributeUsage(AttributeTargets.Field)]
    public class PropertyOrderAttribute : PropertyAttribute {
        public int Order { get; }
        public PropertyOrderAttribute(int order) { Order = order; }
    }
}
