using System;
using UnityEngine;

namespace InspectorKit {

    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = true)]
    public sealed class ShowIfAttribute : PropertyAttribute {
        public string ConditionMember { get; }
        public object CompareValue    { get; }
        public bool   HasCompareValue { get; }

        public ShowIfAttribute(string boolMemberName) {
            ConditionMember = boolMemberName;
            HasCompareValue = false;
        }

        public ShowIfAttribute(string memberName, object compareValue) {
            ConditionMember = memberName;
            CompareValue    = compareValue;
            HasCompareValue = true;
        }
    }

    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = true)]
    public sealed class HideIfAttribute : PropertyAttribute {
        public string ConditionMember { get; }
        public object CompareValue    { get; }
        public bool   HasCompareValue { get; }

        public HideIfAttribute(string boolMemberName) {
            ConditionMember = boolMemberName;
            HasCompareValue = false;
        }

        public HideIfAttribute(string memberName, object compareValue) {
            ConditionMember = memberName;
            CompareValue    = compareValue;
            HasCompareValue = true;
        }
    }
}
