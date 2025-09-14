using UnityEngine;

/// <summary>
/// 새로운 입력 시스템에 맞게 완전히 재설계된 FlightController
/// 모든 비행체의 기반이 되는 추상 클래스
/// </summary>
public abstract class FlightController : MonoBehaviour
{
    [Header("Basic Flight Components")]
    /// <summary>
    /// 비행체의 물리 처리를 담당하는 Rigidbody
    /// </summary>
    [SerializeField] protected Rigidbody rb;
    /// <summary>
    /// 입력 처리 인터페이스 (플레이어용/AI용 구분)
    /// </summary>
    protected IFlightInput flightInput;

    [Header("Speed Settings")]
    /// <summary>
    /// 최대 비행 속도 (m/s)
    /// </summary>
    [SerializeField] protected float maxSpeed = 50f;
    /// <summary>
    /// 부스터 사용 시 최대 속도 (m/s)
    /// </summary>
    [SerializeField] protected float maxBoostSpeed = 80f;

    [Header("Angular Motion Settings")]
    /// <summary>
    /// 최대 각속도
    /// </summary>
    [SerializeField] protected float maxAngularSpeed = 5f;
    /// <summary>
    /// 회전 가속도 (각속도 변화율)
    /// </summary>
    [SerializeField] protected float angularAcceleration = 10f;

    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody>();
        flightInput = GetComponent<IFlightInput>();
    }

    protected virtual void Start()
    {
        SubscribeToInputEvents();
    }

    protected virtual void OnDestroy()
    {
        UnsubscribeFromInputEvents();
    }

    protected virtual void FixedUpdate()
    {
        if (flightInput != null)
        {
            HandleFlightInput();
            LimitMaxSpeed();
        }
    }

    /// <summary>
    /// 새로운 입력 이벤트들에 구독
    /// </summary>
    protected virtual void SubscribeToInputEvents()
    {
        if (flightInput != null)
        {

        }
    }

    /// <summary>
    /// 입력 이벤트 구독 해제
    /// </summary>
    protected virtual void UnsubscribeFromInputEvents()
    {
        if (flightInput != null)
        {

        }
    }

    /// <summary>
    /// 연속적인 비행 입력 처리 - 각 비행체에서 구현 필수
    /// </summary>
    protected abstract void HandleFlightInput();

    /// <summary>
    /// 최대 속도 제한
    /// </summary>
    protected virtual void LimitMaxSpeed()
    {
        if (rb.linearVelocity.magnitude > maxSpeed)
        {
            rb.linearVelocity = rb.linearVelocity.normalized * maxSpeed;
        }
    }

    // 입력값 접근 유틸리티 메서드들
    /// <summary>
    /// 피치 입력값 반환 (W/S)
    /// </summary>
    protected float GetPitchInput() => flightInput?.PitchInput ?? 0f;

    /// <summary>
    /// 요 입력값 반환 (A/D)
    /// </summary>
    protected float GetYawInput() => flightInput?.YawInput ?? 0f;

    /// <summary>
    /// 롤 입력값 반환 (Q/E)
    /// </summary>
    protected float GetRollInput() => flightInput?.RollInput ?? 0f;

    /// <summary>
    /// 스로틀 입력값 반환 (Space/C)
    /// </summary>
    protected float GetThrottleInput() => flightInput?.ThrottleInput ?? 0f;

    /// <summary>
    /// 마우스 입력값 반환 (조준 시스템용)
    /// </summary>
    protected Vector2 GetLookInput() => flightInput?.LookInput ?? Vector2.zero;

    // 입력 상태 확인 유틸리티 메서드들

    /// <summary>
    /// 현재 속도 반환 (m/s)
    /// </summary>
    protected float GetCurrentSpeed() => rb.linearVelocity.magnitude;

    /// <summary>
    /// 현재 적용되는 최대 속도 반환
    /// </summary>
    protected float GetCurrentMaxSpeed() => maxSpeed;
}