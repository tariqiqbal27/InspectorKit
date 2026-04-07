using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace InspectorKit.Tests
{
    public class AssetPreviewTest : MonoBehaviour {

        [AssetPreview]
        [SerializeField] private Sprite icon;

        [AssetPreview(64)]  // custom size in pixels (default: 48)
        public Texture2D thumbnail;

    }
}
