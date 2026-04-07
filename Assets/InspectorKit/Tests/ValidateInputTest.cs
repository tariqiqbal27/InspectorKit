using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace InspectorKit.Tests
{
    public class ValidateInputTest : MonoBehaviour
    {

        [ValidateInput("IsPositive", "Value must be greater than zero.")]
        public float spawnRadius;

        private bool IsPositive(float value) => value > 0f;

    }
}
