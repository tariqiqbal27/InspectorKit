using System;
using UnityEngine;
namespace InspectorKit {

    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = true)]
    public sealed class FoldoutGroupAttribute : PropertyAttribute {
        public string GroupName    { get; }
        public bool   DefaultOpen  { get; }

        public FoldoutGroupAttribute(string groupName, bool defaultOpen = true) {
            GroupName   = groupName;
            DefaultOpen = defaultOpen;
        }
    }

    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = true)]
    public sealed class BoxGroupAttribute : PropertyAttribute {
        public string GroupName   { get; }
        public bool   ShowLabel   { get; }
        public bool   CenterTitle { get; }

        public BoxGroupAttribute(string groupName, bool showLabel = true, bool centerTitle = false) {
            GroupName   = groupName;
            ShowLabel   = showLabel;
            CenterTitle = centerTitle;
        }
    }
}
