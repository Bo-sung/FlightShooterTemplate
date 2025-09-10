using UnityEngine;

/// <summary>
/// 미사일 타입 비행체 컨트롤러
/// 항상 전진하며 AI 입력을 통해 타겟을 추적하는 특성
/// </summary>
public class MissileFlightController : FlightController
{
    [Header("Missile Settings")]
    /// <summary>
    /// 미사일 추진력 (항상 최대 출력)
    /// </summary>
    [SerializeField] private float acceleration = 2000f;
    /// <summary>
    /// 회전 속도 (타겟 추적 시 사용)
    /// </summary>
    [SerializeField] protected float turnSpeed = 100f;
    /// <summary>
    /// 최대 회전 각속도 제한
    /// </summary>
    [SerializeField] private float maxAngularVelocity = 10f;

    protected override void Awake()
    {
        base.Awake();
        // 미사일은 각속도 제한 설정
        rb.maxAngularVelocity = maxAngularVelocity;
    }

    protected override void HandleFlightInput()
    {
        HandleMovement();
        HandleRotation();
    }

    /// <summary>
    /// 미사일 추진 처리 - 항상 최대 출력으로 전진
    /// </summary>
    private void HandleMovement()
    {
        // 미사일은 항상 최고 추력으로 전진 (풀 스로틀 상태)
        Vector3 forwardThrust = transform.forward * acceleration;
        rb.AddForce(forwardThrust);
    }

    /// <summary>
    /// 미사일 회전 처리 - AI 입력에 따른 요/피치/롤 조작
    /// </summary>
    private void HandleRotation()
    {
        Vector2 moveInput = GetMoveInput();

        // 요(Yaw) - A/D 입력 (좌우 회전)
        float yaw = moveInput.x * turnSpeed * Time.fixedDeltaTime;
        rb.AddTorque(transform.up * yaw);

        // 피치(Pitch) - W/S 입력을 피치로 사용 (AI가 타겟 추적용으로 설정)
        float pitch = moveInput.y * turnSpeed * Time.fixedDeltaTime;
        rb.AddTorque(transform.right * pitch);

        // 롤은 이벤트 기반으로 처리 (급기동 시 사용)
    }

    /// <summary>
    /// 급기동용 롤 왼쪽
    /// </summary>
    protected override void OnRollLeftInput()
    {
        Vector3 rollTorque = -transform.forward * turnSpeed * 2f;
        rb.AddTorque(rollTorque, ForceMode.Impulse);
    }

    /// <summary>
    /// 급기동용 롤 오른쪽
    /// </summary>
    protected override void OnRollRightInput()
    {
        Vector3 rollTorque = transform.forward * turnSpeed * 2f;
        rb.AddTorque(rollTorque, ForceMode.Impulse);
    }

    /// <summary>
    /// 미사일은 상승/하강 대신 급격한 피치 변경 사용
    /// </summary>
    protected override void OnPitchUpInput()
    {
        Vector3 pitchTorque = -transform.right * turnSpeed * 3f;
        rb.AddTorque(pitchTorque, ForceMode.Impulse);
    }

    protected override void OnPitchDownInput()
    {
        Vector3 pitchTorque = transform.right * turnSpeed * 3f;
        rb.AddTorque(pitchTorque, ForceMode.Impulse);
    }
}