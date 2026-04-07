using System;
using UnityEngine;

namespace InspectorKit {

    [AttributeUsage(AttributeTargets.Field)]
    public class TabGroupAttribute : PropertyAttribute {
        public string GroupName { get; }
        public string TabName   { get; }
        public TabGroupAttribute(string groupName, string tabName) {
            GroupName = groupName;
            TabName   = tabName;
        }
    }

    [AttributeUsage(AttributeTargets.Field)]
    public class BeginTabGroupAttribute : Attribute {
        public string GroupKey { get; }
        public BeginTabGroupAttribute(string groupKey) { GroupKey = groupKey; }
    }

    [AttributeUsage(AttributeTargets.Field)]
    public class TabAttribute : Attribute {
        public string TabName { get; }
        public TabAttribute(string tabName) { TabName = tabName; }
    }

    [AttributeUsage(AttributeTargets.Field)]
    public class EndTabGroupAttribute : Attribute { }
}
