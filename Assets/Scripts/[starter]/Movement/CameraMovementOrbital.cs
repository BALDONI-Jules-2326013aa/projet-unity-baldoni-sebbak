using UnityEngine;

namespace BUT
{
    public class CameraMovementOrbitalSimple : MonoBehaviour
    {
        [Header("Vitesse de rotation")]
        public float rotationSpeed = 200f;

        [Header("Limites verticale (degrés)")]
        public Vector2 rotationXLimits = new Vector2(-30f, 60f);

        [Header("Distance caméra derrière le pivot")]
        public float distance = 5f;

        private Vector3 currentRotation;

        private void Start()
        {
            // initialise la rotation avec la rotation actuelle
            currentRotation = transform.rotation.eulerAngles;

            // lock le curseur pour tester
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        private void LateUpdate()
        {
            // lecture directe de la souris
            float mouseX = Input.GetAxis("Mouse X");
            float mouseY = Input.GetAxis("Mouse Y");

            // debug pour vérifier la lecture
            // Debug.Log("MouseX: " + mouseX + " | MouseY: " + mouseY);

            // rotation du pivot
            currentRotation.y += mouseX * rotationSpeed * Time.deltaTime;
            currentRotation.x += -mouseY * rotationSpeed * Time.deltaTime;
            currentRotation.x = Mathf.Clamp(currentRotation.x, rotationXLimits.x, rotationXLimits.y);

            transform.rotation = Quaternion.Euler(currentRotation.x, currentRotation.y, 0);

            // repositionner la caméra derrière le pivot
            if (transform.childCount > 0)
            {
                Transform cam = transform.GetChild(0); // prend le premier enfant = Main Camera
                cam.localPosition = new Vector3(0, 0, -distance);
                cam.localRotation = Quaternion.identity;
            }
        }
    }
}