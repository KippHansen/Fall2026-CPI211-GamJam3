using UnityEngine;

namespace Aly3D.ElementKeys.Examples
{
    public class RotateMe : MonoBehaviour
    {
        [SerializeField] float rotationSpeed = 30f;
        [SerializeField] Vector3 direction = Vector3.up;

        Quaternion rotation;

        void Start()
        {
            rotation = transform.rotation;
        }

        void Update()
        {
            transform.Rotate(direction.normalized * rotationSpeed * Time.deltaTime, Space.Self);
        }

        public void ResetRotation()
        {
            transform.rotation = rotation;
        }
    }
}