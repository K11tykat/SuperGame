using UnityEngine;
using UnityEngine.UI;

namespace MyGame
{
    [RequireComponent(typeof(CharacterController))]
    public class FPSController : MonoBehaviour
    {
        [Header("Настройки движения")]
        [Tooltip("Скорость ходьбы в единицах в секунду.")]
        public float walkSpeed = 5f;
        
        [Tooltip("Скорость бега при удерживании клавиши Shift.")]
        public float runSpeed = 10f;
        
        [Tooltip("Насколько высоко может прыгнуть игрок.")]
        public float jumpHeight = 1.5f;
        
        [Tooltip("Сила гравитации, действующая на игрока.")]
        public float gravity = -9.81f;

        [Header("Система стамины")]
        [Tooltip("Ссылка на ползунок выносливости в UI.")]
        public Slider staminaSlider;
        public float maxStamina = 100f;
        private float currentStamina;

        [Header("Настройки камеры")]
        [Tooltip("Ссылка на Main Camera.")]
        public Transform playerCamera;
        [Tooltip("Базовый множитель чувствительности мыши.")]
        public float sensitivityMultiplier = 2f;
        public float lookXLimit = 85f;
        
        private CharacterController characterController;
        private Vector3 moveDirection = Vector3.zero;
        private float rotationX = 0;

        void Start()
        {
            characterController = GetComponent<CharacterController>();
            currentStamina = maxStamina;
            
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        void Update()
        {
            float currentSensitivity = GameSettingsMenu.MouseSensitivity * sensitivityMultiplier;

            rotationX += -Input.GetAxis("Mouse Y") * currentSensitivity;
            rotationX = Mathf.Clamp(rotationX, -lookXLimit, lookXLimit);
            playerCamera.localRotation = Quaternion.Euler(rotationX, 0, 0);
            transform.rotation *= Quaternion.Euler(0, Input.GetAxis("Mouse X") * currentSensitivity, 0);
            
            bool isMoving = Input.GetAxis("Vertical") != 0 || Input.GetAxis("Horizontal") != 0;
            bool isRunning = Input.GetKey(KeyCode.LeftShift) && currentStamina > 0 && isMoving;
            
            if (isRunning)
            {
                currentStamina -= 20 * Time.deltaTime; 
            }
            else if (currentStamina < maxStamina)
            {
                currentStamina += 10 * Time.deltaTime; 
            }
            
            if (staminaSlider != null) staminaSlider.value = currentStamina;
            
            float curSpeedX = (isRunning ? runSpeed : walkSpeed) * Input.GetAxis("Vertical");
            float curSpeedY = (isRunning ? runSpeed : walkSpeed) * Input.GetAxis("Horizontal");
            float moveDirectionY = moveDirection.y;
            
            moveDirection = (transform.forward * curSpeedX) + (transform.right * curSpeedY);
            
            if (Input.GetButton("Jump") && characterController.isGrounded)
            {
                moveDirection.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            }
            else
            {
                moveDirection.y = moveDirectionY;
            }
            
            if (!characterController.isGrounded)
            {
                moveDirection.y += gravity * Time.deltaTime;
            }
            
            characterController.Move(moveDirection * Time.deltaTime);
        }
    }
}