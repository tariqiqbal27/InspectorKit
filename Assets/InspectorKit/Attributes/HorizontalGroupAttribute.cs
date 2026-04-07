using System;
using UnityEngine;

namespace InspectorKit {

    [AttributeUsage(AttributeTargets.Field)]
    public class HorizontalGroupAttribute : PropertyAttribute {
        public string GroupName { get; }
        public float  Width     { get; }   // 0 = equal share
        public HorizontalGroupAttribute(string groupName, float width = 0f) {
            GroupName = groupName;
            Width     = width;
        }
    }
}
