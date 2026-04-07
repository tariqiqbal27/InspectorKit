using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace InspectorKit.Tests
{
    class LabelTest : MonoBehaviour
    {
        [LabelText("Maximum Health Points")]
        public float maxHealth;

        [LabelText("AI Follow Target")]
        public Transform target;
    }
}
