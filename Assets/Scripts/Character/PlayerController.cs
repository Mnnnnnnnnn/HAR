using UnityEngine;
using System.Collections;
using System;

public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float sprintMultiplier = 1.8f;

    [Header("Dodge Roll Settings")]
    [SerializeField] private float rollDistance = 5f;
    [SerializeField] private float rollDuration = 0.5f;
    [SerializeField] private float rollCooldown = 1f;

    [Header("Boundary Settings")]
    [SerializeField] private float boundaryX = 10f;
    [SerializeField] private float boundaryZ = 10f;

    private Rigidbody _rigidbody;
    private PlayerStats _playerStats;
    private Vector3 _moveDirection;
    private bool _isRolling = false;
    private bool _isSprinting = false;
    private float _lastRollTime = -999f;

    // Event for roll cooldown UI
    public event Action<float> OnRollCooldownUpdate;
    public float RollCooldownRemaining => Mathf.Max(0f, rollCooldown - (Time.time - _lastRollTime));
    public bool IsRollOnCooldown => Time.time < _lastRollTime + rollCooldown;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
        _playerStats = GetComponent<PlayerStats>();
    }
    
    private void Update()
    {
        // Dodge roll input - check stamina and cooldown
        if (Input.GetKeyDown(KeyCode.Space) && !_isRolling && !IsRollOnCooldown)
        {
            // Check stamina if PlayerStats exists, otherwise allow roll
            bool hasEnoughStamina = _playerStats == null || _playerStats.HasStamina(_playerStats.GetRollStaminaCost());

            if (hasEnoughStamina)
            {
                StartCoroutine(DodgeRoll());
                return;
            }
        }

        // Skip normal movement during roll
        if (_isRolling)
            return;

        // Get input from WASD keys
        float horizontal = Input.GetAxisRaw("Horizontal"); // A/D or Left/Right
        float vertical = Input.GetAxisRaw("Vertical");     // W/S or Up/Down

        // Calculate move direction (XZ plane for 2.5D)
        _moveDirection = new Vector3(horizontal, 0f, vertical).normalized;

        // Regenerate stamina when not sprinting or rolling (if PlayerStats exists)
        if (!_isSprinting && !_isRolling && _playerStats != null)
        {
            _playerStats.RegenerateStamina(Time.deltaTime);
        }

        // Update roll cooldown UI
        if (IsRollOnCooldown)
        {
            OnRollCooldownUpdate?.Invoke(RollCooldownRemaining);
        }
    }
    
    private void FixedUpdate()
    {
        // Skip normal movement during roll
        if (_isRolling)
            return;

        // Move the player using Rigidbody
        if (_moveDirection.magnitude >= 0.1f)
        {
            // Check for sprint input and stamina
            float currentSpeed = moveSpeed;
            bool wantsToSprint = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);

            // Check stamina if PlayerStats exists, otherwise allow sprint
            bool canSprint = _playerStats == null || _playerStats.HasStamina(0.1f);

            if (wantsToSprint && canSprint)
            {
                currentSpeed *= sprintMultiplier;
                _isSprinting = true;
                // Consume stamina per fixed update (if PlayerStats exists)
                if (_playerStats != null)
                {
                    _playerStats.ConsumeStamina(_playerStats.GetSprintStaminaCost() * Time.fixedDeltaTime);
                }
            }
            else
            {
                _isSprinting = false;
            }

            Vector3 targetPosition = _rigidbody.position + _moveDirection * currentSpeed * Time.fixedDeltaTime;

            // Clamp position within boundaries
            targetPosition.x = Mathf.Clamp(targetPosition.x, -boundaryX, boundaryX);
            targetPosition.z = Mathf.Clamp(targetPosition.z, -boundaryZ, boundaryZ);

            _rigidbody.MovePosition(targetPosition);
        }
        else
        {
            _isSprinting = false;
        }
    }

    private IEnumerator DodgeRoll()
    {
        // Consume stamina for roll (if PlayerStats exists)
        if (_playerStats != null)
        {
            _playerStats.ConsumeStamina(_playerStats.GetRollStaminaCost());
        }

        _isRolling = true;
        _lastRollTime = Time.time;

        // Determine roll direction (use current move direction, or forward if not moving)
        Vector3 rollDirection = _moveDirection.magnitude > 0.1f ? _moveDirection : transform.forward;
        rollDirection.Normalize();

        float elapsedTime = 0f;
        Vector3 startPosition = _rigidbody.position;
        Vector3 targetPosition = startPosition + rollDirection * rollDistance;

        // Clamp target position within boundaries
        targetPosition.x = Mathf.Clamp(targetPosition.x, -boundaryX, boundaryX);
        targetPosition.z = Mathf.Clamp(targetPosition.z, -boundaryZ, boundaryZ);

        // Perform roll movement
        while (elapsedTime < rollDuration)
        {
            elapsedTime += Time.fixedDeltaTime;
            float t = elapsedTime / rollDuration;

            // Use smooth curve for roll movement
            float smoothT = Mathf.SmoothStep(0f, 1f, t);
            Vector3 newPosition = Vector3.Lerp(startPosition, targetPosition, smoothT);

            _rigidbody.MovePosition(newPosition);

            yield return new WaitForFixedUpdate();
        }

        _isRolling = false;
    }
}