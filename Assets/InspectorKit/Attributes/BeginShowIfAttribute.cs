using System;
using UnityEngine;

namespace InspectorKit {

    [AttributeUsage(AttributeTargets.Field)]
    public class BeginShowIfAttribute : Attribute {
        public string ConditionMember { get; }
        public bool HasCompareValue { get; }
        public object CompareValue { get; }

        public BeginShowIfAttribute(string conditionMember) {
            ConditionMember = conditionMember;
        }
        public BeginShowIfAttribute(string conditionMember, object compareValue) {
            ConditionMember = conditionMember;
            HasCompareValue = true;
            CompareValue = compareValue;
        }
    }

    [AttributeUsage(AttributeTargets.Field)]
    public class EndShowIfAttribute : Attribute { }

    [AttributeUsage(AttributeTargets.Field)]
    public class BeginHideIfAttribute : Attribute {
        public string ConditionMember { get; }
        public bool HasCompareValue { get; }
        public object CompareValue { get; }

        public BeginHideIfAttribute(string conditionMember) {
            ConditionMember = conditionMember;
        }
        public BeginHideIfAttribute(string conditionMember, object compareValue) {
            ConditionMember = conditionMember;
            HasCompareValue = true;
            CompareValue = compareValue;
        }
    }

    [AttributeUsage(AttributeTargets.Field)]
    public class EndHideIfAttribute : Attribute { }
}
