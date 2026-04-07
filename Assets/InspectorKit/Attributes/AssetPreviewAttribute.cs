using System;
using UnityEngine;

namespace InspectorKit {

    [AttributeUsage(AttributeTargets.Field)]
    public class AssetPreviewAttribute : PropertyAttribute {
        public int  PreviewSize { get; }
        public AssetPreviewAttribute(int previewSize = 64) { PreviewSize = previewSize; }
    }
}
