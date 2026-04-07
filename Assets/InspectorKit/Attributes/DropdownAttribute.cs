using System;
using UnityEngine;

namespace InspectorKit {

    [AttributeUsage(AttributeTargets.Field)]
    public class DropdownAttribute : PropertyAttribute {
        public string MemberName { get; }
        public DropdownAttribute(string memberName) { MemberName = memberName; }
    }
}
