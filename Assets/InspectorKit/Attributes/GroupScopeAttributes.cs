using System;
using UnityEngine;

namespace InspectorKit {

    public class BeginBoxGroupAttribute : Attribute {
        public string Label       { get; }
        public bool   ShowLabel   { get; }
        public bool   CenterTitle { get; }
        public BeginBoxGroupAttribute(string label = null, bool showLabel = true, bool centerTitle = false) {
            Label       = label;
            ShowLabel   = showLabel && !string.IsNullOrEmpty(label);
            CenterTitle = centerTitle;
        }
    }

    [AttributeUsage(AttributeTargets.Field)]
    public class EndBoxGroupAttribute : Attribute { }

    [AttributeUsage(AttributeTargets.Field)]
    public class BeginFoldoutGroupAttribute : Attribute {
        public string GroupName { get; }
        public bool DefaultOpen { get; }
        public BeginFoldoutGroupAttribute(string groupName, bool defaultOpen = true) {
            GroupName = groupName;
            DefaultOpen = defaultOpen;
        }
    }

    [AttributeUsage(AttributeTargets.Field)]
    public class EndFoldoutGroupAttribute : Attribute { }

    [AttributeUsage(AttributeTargets.Field)]
    public class BeginHorizontalGroupAttribute : Attribute { }

    [AttributeUsage(AttributeTargets.Field)]
    public class EndHorizontalGroupAttribute : Attribute { }
}
