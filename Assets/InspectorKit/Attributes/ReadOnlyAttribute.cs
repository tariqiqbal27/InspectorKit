using System;
using UnityEngine;

namespace InspectorKit {

    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = true)]
    public sealed class ReadOnlyAttribute : PropertyAttribute {
        /// <summary>Optional tooltip explaining why the field is read-only.</summary>
        public string Reason { get; }

        public ReadOnlyAttribute(string reason = null) {
            Reason = reason;
        }
    }
}
