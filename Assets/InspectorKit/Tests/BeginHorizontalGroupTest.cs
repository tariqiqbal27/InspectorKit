using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace InspectorKit.Tests
{
    public class BeginHorizontalGroupTest : MonoBehaviour
    {
        [BeginHorizontalGroup]
        public bool A;
        public bool B;
        public bool C;
        [EndHorizontalGroup]

        public string outsideHorizontal;

        [BeginHorizontalGroup]
        public bool D;
        public bool E;
        public bool F;

        // Does not require [EndHorizontalGroup] as no other member below it
    }
}
