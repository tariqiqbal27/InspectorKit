using InspectorKit;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace InspectorKit.Tests
{
    public class SearchableTest:MonoBehaviour
    {
        [Searchable]
        public List<string> tags;
    }
}
