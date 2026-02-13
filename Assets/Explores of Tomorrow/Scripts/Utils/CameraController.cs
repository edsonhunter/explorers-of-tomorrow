using Explores_of_Tomorrow.Controller.Player;
using UnityEngine;

namespace Explores_of_Tomorrow.Utils
{
    public class CameraController : MonoBehaviour
    {
        public float Speed = 0.05f;

        private void Update()
        {
            float xAxisValue = Input.GetAxis("Horizontal") * Speed;
            float yAxisValue = Input.GetAxis("Vertical") * Speed;
            float zValue = 0.0f;

            if (Input.GetKey(KeyCode.Q))
            {
                zValue = -Speed;
            }

            if (Input.GetKey(KeyCode.E))
            {
                zValue = Speed;
            }

            transform.position = new Vector3(transform.position.x + xAxisValue, transform.position.y + yAxisValue, transform.position.z + zValue);
        }
    }
}