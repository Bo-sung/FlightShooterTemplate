using UnityEngine;
using UnityEngine.InputSystem;
using System;

public class PlayerFlightInput : MonoBehaviour, IFlightInput
{
    private FlightSimulation_InputActions inputActions;

    // 비행 관련 입력값들
    public float PitchInput { get; private set; }
    public float YawInput { get; private set; }
    public float RollInput { get; private set; }
    public float ThrottleInput { get; private set; }
    public Vector2 LookInput { get; private set; }

    // 상태 확인용
    public bool IsAttacking { get; private set; }
    public bool IsZooming { get; private set; }
    public bool IsUsingSkill { get; private set; }

    // 공격 이벤트
    public event Action OnAttackStarted;
    public event Action OnAttackHeld;
    public event Action OnAttackReleased;

    // 줌 이벤트
    public event Action OnZoomStarted;
    public event Action OnZoomReleased;

    // 스킬 이벤트
    public event Action OnNextSkill;
    public event Action OnPreviousSkill;
    public event Action OnUseSkillStarted;
    public event Action OnUseSkillHeld;
    public event Action OnUseSkillReleased;

    private void Awake()
    {
        inputActions = new FlightSimulation_InputActions();
    }

    private void OnEnable()
    {
        inputActions.Flight.Enable();

        // 공격 입력 처리 (started, performed, canceled)
        inputActions.Flight.Attack.started += OnAttackInputStarted;
        inputActions.Flight.Attack.canceled += OnAttackInputCanceled;

        // 줌 입력 처리
        inputActions.Flight.Zoom.started += OnZoomInputStarted;
        inputActions.Flight.Zoom.canceled += OnZoomInputCanceled;

        // 스킬 사용 입력 처리
        inputActions.Flight.UseSkill.started += OnUseSkillInputStarted;
        inputActions.Flight.UseSkill.canceled += OnUseSkillInputCanceled;

        // 스킬 전환 (휠)
        inputActions.Flight.SkillWheel.performed += OnSkillWheel;
    }

    private void OnDisable()
    {
        inputActions.Flight.Disable();
    }

    private void Update()
    {
        // 연속적인 입력값 업데이트
        PitchInput = inputActions.Flight.Pitch.ReadValue<float>();
        YawInput = inputActions.Flight.Yaw.ReadValue<float>();
        RollInput = inputActions.Flight.Roll.ReadValue<float>();
        ThrottleInput = inputActions.Flight.Throttle.ReadValue<float>();
        LookInput = inputActions.Flight.Look.ReadValue<Vector2>();

        // 지속적인 입력 이벤트 처리
        if (IsAttacking)
            OnAttackHeld?.Invoke();

        if (IsUsingSkill)
            OnUseSkillHeld?.Invoke();
    }

    // 입력 콜백
    private void OnAttackInputStarted(InputAction.CallbackContext context)
    {
        IsAttacking = true;
        OnAttackStarted?.Invoke();
    }

    private void OnAttackInputCanceled(InputAction.CallbackContext context)
    {
        IsAttacking = false;
        OnAttackReleased?.Invoke();
    }

    private void OnZoomInputStarted(InputAction.CallbackContext context)
    {
        IsZooming = true;
        OnZoomStarted?.Invoke();
    }

    private void OnZoomInputCanceled(InputAction.CallbackContext context)
    {
        IsZooming = false;
        OnZoomReleased?.Invoke();
    }

    private void OnUseSkillInputStarted(InputAction.CallbackContext context)
    {
        IsUsingSkill = true;
        OnUseSkillStarted?.Invoke();
    }

    private void OnUseSkillInputCanceled(InputAction.CallbackContext context)
    {
        IsUsingSkill = false;
        OnUseSkillReleased?.Invoke();
    }

    private void OnSkillWheel(InputAction.CallbackContext context)
    {
        Vector2 wheelValue = context.ReadValue<Vector2>();

        if (wheelValue.y > 0)
            OnNextSkill?.Invoke();
        else if (wheelValue.y < 0)
            OnPreviousSkill?.Invoke();
    }

    private void OnDestroy()
    {
        inputActions?.Dispose();
    }
}