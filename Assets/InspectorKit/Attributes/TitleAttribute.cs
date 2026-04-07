using System;
using UnityEngine;

namespace InspectorKit {

    [AttributeUsage(AttributeTargets.Field, AllowMultiple = true)]
    public class TitleAttribute : PropertyAttribute {
        public string Title    { get; }
        public string Subtitle { get; }
        public bool   Line     { get; }
        public TitleAttribute(string title, string subtitle = null, bool line = true) {
            Title    = title;
            Subtitle = subtitle;
            Line     = line;
        }
    }
}
