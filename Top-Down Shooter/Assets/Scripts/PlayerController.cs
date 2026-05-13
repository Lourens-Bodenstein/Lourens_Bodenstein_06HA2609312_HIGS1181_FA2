using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Animations;

namespace TopDown.Movement
{
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(PlayerInput))]
    public class PlayerController : MonoBehaviour
    {
        [SerializeField] private float movementSpeed = 5f;
        [SerializeField] private float sprintMultiplier = 2f;
        [SerializeField] private GameObject bulletPrefab;
        [SerializeField] private Transform firePoint;

        public float speed = 20f;
        private Rigidbody2D body;
        private Vector2 targetLookPosition;
        protected Vector3 currentInput;
        private bool isSprinting;
        private void Update()
        {
            this.LookAt(targetLookPosition);
        }
        private void OnLook(InputValue value)
        {
            Vector2 mouseScreenPos = value.Get<Vector2>();
            Vector3 worldPos = Camera.main.ScreenToWorldPoint(new Vector3(mouseScreenPos.x, mouseScreenPos.y, Camera.main.nearClipPlane));
            worldPos.z = 0;
            targetLookPosition = worldPos;
        }
        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
        }
        private void FixedUpdate()
        {
            float speedToApply = movementSpeed;
            if (isSprinting)
            {
                speedToApply *= sprintMultiplier;
            }
            body.linearVelocity = currentInput.normalized * speedToApply;
        }
        private void OnSprint(InputValue value)
        {
            isSprinting = value.isPressed;
        }
        private void OnMove(InputValue value)
        {
            Vector2 input = value.Get<Vector2>();
            currentInput = new Vector3(input.x, input.y, 0);
        }
        protected void LookAt(Vector3 target)
        {
            float lookAngle = AngleBetweenTwoPoints(transform.position,target) + 90;
            transform.eulerAngles = new Vector3(0, 0, lookAngle);
        }
        private float AngleBetweenTwoPoints(Vector3 a, Vector3 b)
        {
            return Mathf.Atan2(a.y - b.y, a.x - b.x) * Mathf.Rad2Deg;
        }
        private void OnAttack(InputValue value)
        {
            if (value.isPressed)
            {
                Shoot();
            }
        }
        private void Shoot()
        {
            if (bulletPrefab != null && firePoint != null)
            {
                GameObject bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);

                Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();
                rb.linearVelocity = firePoint.up * speed;
            }
        }

    }
}
