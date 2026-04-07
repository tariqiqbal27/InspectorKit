using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace InspectorKit.Tests
{
    public class PropertyOrderTest: MonoBehaviour
    {

        [PropertyOrder(-10)]   // appears before fields with order 0 (default)
        public string id;

        [PropertyOrder(100)]   // pushed to the bottom
        public bool debugMode;

    }
}
