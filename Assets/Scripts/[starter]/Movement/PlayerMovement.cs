using UnityEngine;

namespace BUT
{
    [RequireComponent(typeof(CharacterController))]
    public class PlayerMovement : MonoBehaviour
    {
        [Header("Références")]
        public Transform cam;
        public Animator animator;
        public Transform respawnPoint;

        [Header("Déplacement")]
        public float walkSpeed = 5f;
        public float sprintSpeed = 8f;

        [Header("Saut & Gravité")]
        public float jumpHeight = 1.5f;
        public float gravity = -9.81f;

        [Header("Combat")]
        public float hitPushBack = 2f;

        private CharacterController controller;
        private Vector3 velocity;
        private bool isSprinting;
        private bool isGrounded;

        void Start()
        {
            controller = GetComponent<CharacterController>();
            if (!cam) cam = Camera.main.transform;

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        void Update()
        {
            CheckGround();
            HandleMovement();
            HandleJump();
            HandleAnimations();
        }

        void CheckGround()
        {
            isGrounded = controller.isGrounded;

            if (isGrounded && velocity.y < 0)
                velocity.y = -2f; 
        }

        void HandleMovement()
        {
            float h = Input.GetAxis("Horizontal");
            float v = Input.GetAxis("Vertical");
            Vector3 inputDir = new Vector3(h, 0, v).normalized;

            isSprinting = Input.GetKey(KeyCode.LeftShift);
            float speed = isSprinting ? sprintSpeed : walkSpeed;

            if (inputDir.magnitude >= 0.1f)
            {
                float targetAngle = Mathf.Atan2(inputDir.x, inputDir.z) * Mathf.Rad2Deg + cam.eulerAngles.y;
                transform.rotation = Quaternion.Euler(0, targetAngle, 0);

                Vector3 moveDir = Quaternion.Euler(0, cam.eulerAngles.y, 0) * inputDir;
                controller.Move(moveDir * speed * Time.deltaTime);
            }

            velocity.y += gravity * Time.deltaTime;
            controller.Move(velocity * Time.deltaTime);
        }

        void HandleJump()
        {
            if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
            {
                velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);

                if (animator)
                    animator.SetTrigger("Jump");
            }
        }

        void HandleAnimations()
        {
            if (!animator) return;

            bool isMoving = Input.GetAxis("Horizontal") != 0 || Input.GetAxis("Vertical") != 0;
            animator.SetBool("Move", isMoving);
        }


        public void PushBack(Vector3 fromDirection)
        {
            controller.Move(fromDirection.normalized * hitPushBack);
        }

        public void Respawn()
        {
            if (!respawnPoint)
            {
                Debug.LogWarning("pas de respawn point!!!!!!!!");
                return;
            }

            controller.enabled = false;
            transform.position = respawnPoint.position;
            velocity = Vector3.zero;
            controller.enabled = true;
        }
    }
}
