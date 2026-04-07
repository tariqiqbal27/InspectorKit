using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace InspectorKit.Tests
{
    public class GUIColorTest : MonoBehaviour
    {
        [GUIColor(1f, 0.4f, 0.4f)]   // red tint — danger field
        public float selfDestructDelay;

        [GUIColor(0.4f, 1f, 0.4f)]   // green tint — safe value
        public float healAmount;


    }
}
