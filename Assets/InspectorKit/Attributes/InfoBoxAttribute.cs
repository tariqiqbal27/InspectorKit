using System;
using UnityEngine;

namespace InspectorKit {

    public enum InfoBoxType { Info, Warning, Error }

    [AttributeUsage(AttributeTargets.Field, AllowMultiple = true, Inherited = true)]
    public sealed class InfoBoxAttribute : PropertyAttribute {
        public string      Message       { get; }
        public InfoBoxType BoxType       { get; }
        public string      ConditionName { get; } // optional bool member name

        public InfoBoxAttribute(string message, InfoBoxType type = InfoBoxType.Info,
            string conditionName = null) {
            Message       = message;
            BoxType       = type;
            ConditionName = conditionName;
        }
    }
}
