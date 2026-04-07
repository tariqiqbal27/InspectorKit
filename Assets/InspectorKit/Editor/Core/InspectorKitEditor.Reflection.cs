#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace InspectorKit.Editor {

    public partial class InspectorKitEditor {

        // Reflection helpers 

        private static bool IsSerializedField(FieldInfo f) {
            if (f.Name == "m_Script") return false;
            if (f.IsPublic && f.GetCustomAttribute<NonSerializedAttribute>() == null) return true;
            if (f.GetCustomAttribute<SerializeField>() != null) return true;
            return false;
        }

        // Returns fields in declaration order, including inherited, stopping at MonoBehaviour/ScriptableObject.
        // Fields with [PropertyOrder] are sorted by their order value; others retain declaration order.
        private static FieldInfo[] GetFieldsOrdered(Type type) {
            var collected = new List<(FieldInfo field, int order, int declarationIndex)>();
            var chain  = new List<Type>();
            Type t = type;

            // Build inheritance chain up to (not including) MB / SO
            while (t != null &&
                   t != typeof(MonoBehaviour) &&
                   t != typeof(ScriptableObject) &&
                   t != typeof(Behaviour) &&
                   t != typeof(Component) &&
                   t != typeof(UnityEngine.Object) &&
                   t != typeof(object)) {
                chain.Add(t);
                t = t.BaseType;
            }

            // Reverse so base class fields come first
            chain.Reverse();

            int idx = 0;
            foreach (var tp in chain) {
                var fields = tp.GetFields(
                    BindingFlags.Instance | BindingFlags.Public |
                    BindingFlags.NonPublic | BindingFlags.DeclaredOnly);
                foreach (var f in fields) {
                    var orderAttr = f.GetCustomAttribute<PropertyOrderAttribute>();
                    int order = orderAttr?.Order ?? 0;
                    collected.Add((f, order, idx++));
                }
            }

            // Stable sort: primary by PropertyOrder, secondary by declaration index
            collected.Sort((a, b) => {
                int cmp = a.order.CompareTo(b.order);
                return cmp != 0 ? cmp : a.declarationIndex.CompareTo(b.declarationIndex);
            });

            return collected.Select(c => c.field).ToArray();
        }
    }
}
#endif
