using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace InspectorKit.Tests
{
    public class ShowIfTest : MonoBehaviour {

        [SerializeField] private bool showIf1;
        [SerializeField] private bool showIf2;

        [ShowIf("showIf1")]
        [SerializeField] private bool field1;
        [ShowIf("showIf1")]
        [SerializeField] private bool field2;

        [ShowIf("showIf2")]
        [SerializeField] private bool field3;
        [ShowIf("showIf2")]
        [SerializeField] private bool field4;
        [LabelText("Show only if option == 2")]
        public int option;
        [ShowIf("option", 2)]   
        public float option2;
    }
}
