using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace InspectorKit.Tests
{
    class TitleTest : MonoBehaviour {

        [Title("Combat Configuration")]
        public float damage;

        // With subtitle and separator line
        [Title("Audio Settings", "Adjust carefully — values are not validated", line: true)]
        public AudioClip clip;

    }
}
