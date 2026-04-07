using System;
using UnityEngine;

namespace InspectorKit {

    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = true)]
    public sealed class RequiredAttribute : PropertyAttribute {
        public string Message { get; }

        public RequiredAttribute(string message = null) {
            Message = message;
        }

        public string GetMessage(string fieldName) {
            return Message ?? $"'{fieldName}' is required but is not assigned!";
        }
    }
}
