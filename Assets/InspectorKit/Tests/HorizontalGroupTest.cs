using InspectorKit;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace InspectorKit.Tests
{
    class HorizontalGroupTest : MonoBehaviour
    {
        [HorizontalGroup("Damage")]
        public float minDamage;

        [HorizontalGroup("Damage")]
        public float maxDamage;

        // Fixed width for a narrow column
        [HorizontalGroup("Toggle", width: 120)]
        public bool isEnabled;

        [HorizontalGroup("Toggle")]
        public string reason;

        
    }
}
