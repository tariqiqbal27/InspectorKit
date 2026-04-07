using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace InspectorKit.Tests
{
    class TagPicker : MonoBehaviour
    {
        [TagPicker]
        public string enemyTag;

        [TagPicker]
        [SerializeField] private string _groundTag;
    }
}
