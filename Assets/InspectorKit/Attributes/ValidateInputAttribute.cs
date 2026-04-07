using System;
using UnityEngine;

namespace InspectorKit {

    [AttributeUsage(AttributeTargets.Field)]
    public class ValidateInputAttribute : PropertyAttribute {
        public string MethodName    { get; }
        public string ErrorMessage  { get; }
        public ValidateInputAttribute(string methodName, string errorMessage = "Invalid value.") {
            MethodName   = methodName;
            ErrorMessage = errorMessage;
        }
    }
}
