using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace InspectorKit.Tests
{
    class TabGroupTest : MonoBehaviour {
        [TabGroup("Settings", "Combat")]
        public float damage = 10f;

        [TabGroup("Settings", "Combat")]
        public float range = 5f;

        [TabGroup("Settings", "Movement")]
        public float speed = 5f;

        [TabGroup("Settings", "Movement")]
        public float acceleration = 2f;


        


    }
}
