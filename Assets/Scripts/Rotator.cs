using UnityEngine;

namespace MyGame
{
    public class Rotator : MonoBehaviour
    {
        [Header("Настройки вращения")]
        [Tooltip("Скорость вращения в градусах в секунду.")]
        public float rotationSpeed = 50f;

        [Header("Настройки полета объекта")]
        [Tooltip("Если это true, объект будет покачиваться вверх-вниз.")]
        public bool enableFloating = true;

        [Tooltip("С какой скоростью объект движется вверх и вниз.")]
        public float floatSpeed = 2f;

        [Tooltip("Расстояние, на которое объект перемещается от своего начального положения.")]
        public float floatHeight = 0.25f;
        
        private Vector3 startPos;

        void Start()
        {
            startPos = transform.position;
        }

        void Update()
        {
            transform.Rotate(Vector3.up * rotationSpeed * Time.deltaTime);
            
            if (enableFloating)
            {
                float newY = startPos.y + Mathf.Sin(Time.time * floatSpeed) * floatHeight;
                
                transform.position = new Vector3(transform.position.x, newY, transform.position.z);
            }
        }
    }
}
