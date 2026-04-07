using System;
using UnityEngine;

namespace InspectorKit {

    [AttributeUsage(AttributeTargets.Field)]
    public class BeginReadOnlyAttribute : Attribute { }

    [AttributeUsage(AttributeTargets.Field)]
    public class EndReadOnlyAttribute : Attribute { }

    [AttributeUsage(AttributeTargets.Field)]
    public class BeginGUIColorAttribute : Attribute {
        public Color Color { get; }
        public BeginGUIColorAttribute(float r, float g, float b, float a = 1f) {
            Color = new Color(r, g, b, a);
        }
    }

    [AttributeUsage(AttributeTargets.Field)]
    public class EndGUIColorAttribute : Attribute { }

    [AttributeUsage(AttributeTargets.Field)]
    public class BeginDisabledAttribute : Attribute {
        public string ConditionMember { get; }
        public BeginDisabledAttribute() { ConditionMember = null; }
        public BeginDisabledAttribute(string conditionMember) { ConditionMember = conditionMember; }
    }

    [AttributeUsage(AttributeTargets.Field)]
    public class EndDisabledAttribute : Attribute { }
}
