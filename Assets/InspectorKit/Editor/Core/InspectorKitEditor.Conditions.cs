#if UNITY_EDITOR
using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace InspectorKit.Editor {

    public partial class InspectorKitEditor {

        // Callback / validation helpers 

        private void InvokeCallback(string methodName) {
            if (string.IsNullOrEmpty(methodName)) return;
            Type t = target.GetType();
            var mi = t.GetMethod(methodName,
                BindingFlags.Instance | BindingFlags.Static |
                BindingFlags.Public   | BindingFlags.NonPublic);
            if (mi == null) {
                Debug.LogWarning($"[InspectorKit] OnValueChanged: method '{methodName}' not found on {t.Name}");
                return;
            }
            try { mi.Invoke(mi.IsStatic ? null : target, null); }
            catch (Exception ex) { Debug.LogError($"[InspectorKit] '{methodName}' threw: {ex.InnerException ?? ex}"); }
        }

        private bool RunValidator(string methodName, FieldInfo field, SerializedProperty prop) {
            Type t = target.GetType();
            var mi = t.GetMethod(methodName,
                BindingFlags.Instance | BindingFlags.Static |
                BindingFlags.Public   | BindingFlags.NonPublic);
            if (mi == null) return true; // method not found — silently pass

            var parameters = mi.GetParameters();
            if (parameters.Length != 1) return true;

            try {
                object arg = prop.propertyType switch {
                    SerializedPropertyType.Integer => (object)prop.intValue,
                    SerializedPropertyType.Float   => prop.floatValue,
                    SerializedPropertyType.String  => prop.stringValue,
                    SerializedPropertyType.Boolean => prop.boolValue,
                    SerializedPropertyType.ObjectReference => prop.objectReferenceValue,
                    _ => null
                };
                object result = mi.Invoke(mi.IsStatic ? null : target, new[] { arg });
                return result is bool b && b;
            } catch {
                return true;
            }
        }

        private static object GetSerializedValue(SerializedProperty prop) {
            return prop.propertyType switch {
                SerializedPropertyType.Integer         => (object)prop.intValue,
                SerializedPropertyType.Float           => prop.floatValue,
                SerializedPropertyType.String          => prop.stringValue,
                SerializedPropertyType.Boolean         => prop.boolValue,
                SerializedPropertyType.ObjectReference => prop.objectReferenceValue,
                SerializedPropertyType.Enum            => prop.enumValueIndex,
                SerializedPropertyType.Color           => prop.colorValue,
                SerializedPropertyType.Vector2         => prop.vector2Value,
                SerializedPropertyType.Vector3         => prop.vector3Value,
                _ => null
            };
        }

        // Condition Evaluation

        // Returns true if the field should be shown, considering [ShowIf]/[HideIf].
        private bool EvaluateVisibility(FieldInfo field) {
            var showIf = field.GetCustomAttribute<ShowIfAttribute>();
            var hideIf = field.GetCustomAttribute<HideIfAttribute>();

            if (showIf != null) {
                bool cond = showIf.HasCompareValue
                    ? EvaluateEquals(showIf.ConditionMember, showIf.CompareValue)
                    : EvaluateCondition(showIf.ConditionMember);
                return cond;
            }

            if (hideIf != null) {
                bool cond = hideIf.HasCompareValue
                    ? EvaluateEquals(hideIf.ConditionMember, hideIf.CompareValue)
                    : EvaluateCondition(hideIf.ConditionMember);
                return !cond;
            }

            return true;
        }

        // Evaluates a bool-returning member (field, property, or method)
        private bool EvaluateCondition(string memberName) {
            if (string.IsNullOrEmpty(memberName)) return true;

            Type t = target.GetType();
            const BindingFlags flags = BindingFlags.Instance | BindingFlags.Static |
                                       BindingFlags.Public   | BindingFlags.NonPublic;

            // Supports "!" prefix for negation
            bool negate = memberName.StartsWith("!");
            string name = negate ? memberName.Substring(1) : memberName;

            object result = null;

            var fi = t.GetField(name, flags);
            if (fi != null) result = fi.GetValue(target);

            var pi = t.GetProperty(name, flags);
            if (pi != null) result = pi.GetValue(target);

            var mi = t.GetMethod(name, flags);
            if (mi != null && mi.GetParameters().Length == 0) result = mi.Invoke(target, null);

            if (result is bool b) return negate ? !b : b;
            return true; // Can't resolve — show by default
        }

        // Evaluates whether a member's value equals the given compareValue
        private bool EvaluateEquals(string memberName, object compareValue) {
            Type t = target.GetType();
            const BindingFlags flags = BindingFlags.Instance | BindingFlags.Static |
                                       BindingFlags.Public   | BindingFlags.NonPublic;

            object value = null;
            var fi = t.GetField(memberName, flags);
            if (fi != null) value = fi.GetValue(target);
            var pi = t.GetProperty(memberName, flags);
            if (pi != null) value = pi.GetValue(target);

            if (value == null) return false;
            try {
                // Handle enum comparisons (compareValue comes in as int from attribute)
                if (value.GetType().IsEnum && compareValue is int intVal) {
                    return (int)value == intVal;
                }
                return value.Equals(Convert.ChangeType(compareValue, value.GetType()));
            } catch {
                return false;
            }
        }
    }
}
#endif
