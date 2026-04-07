using UnityEngine;

namespace InspectorKit.Tests {
    public class RequiredTest : MonoBehaviour {

        [Required]
        public Transform target;

        [Required]
        [SerializeField] private Light lightSource;

    }

}