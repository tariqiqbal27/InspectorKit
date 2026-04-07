using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace InspectorKit.Tests
{
    class PreSufTest : MonoBehaviour
    {
        [Suffix("m/s")]
        public float moveSpeed = 5f;        // shows: [  5  ] m/s

        [Suffix("kg")]
        public float mass = 80f;

        [Suffix("°")]
        public float turnAngle = 45f;

        [Prefix("$")]
        public float cost = 9.99f;          // shows: $ [  9.99  ]

    }
}
