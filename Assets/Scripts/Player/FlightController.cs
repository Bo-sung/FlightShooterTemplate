using UnityEngine;

/// <summary>
/// 모든 비행체의 기반이 되는 추상 클래스
/// 플레이어 빗자루, AI 미사일, 헬기 등 다양한 비행체에서 상속받아 사용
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
        }
    }

    /// <summary>
    /// 입력 이벤트 구독 (필요한 것만 오버라이드하여 사용)
    /// </summary>
    protected virtual void SubscribeToInputEvents()
    {
        if (flightInput != null)
        {
            flightInput.OnAscend += OnPitchUpInput;
            flightInput.OnDescend += OnPitchDownInput;
            flightInput.OnRollLeft += OnRollLeftInput;
            flightInput.OnRollRight += OnRollRightInput;
        }
    }

    /// <summary>
    /// 입력 이벤트 구독 해제
    /// </summary>
    protected virtual void UnsubscribeFromInputEvents()
    {
        if (flightInput != null)
        {
            flightInput.OnAscend -= OnPitchUpInput;
            flightInput.OnDescend -= OnPitchDownInput;
            flightInput.OnRollLeft -= OnRollLeftInput;
            flightInput.OnRollRight -= OnRollRightInput;
        }
    }

    /// <summary>
    /// 연속적인 비행 입력 처리 - 각 비행체에서 구현 필수
    /// </summary>
    protected abstract void HandleFlightInput();

    /// <summary>
    /// Space키 - 피치 업 (기수 올리기) 이벤트 처리
    /// </summary>
    protected virtual void OnPitchUpInput() { }

    /// <summary>
    /// C키 - 피치 다운 (기수 내리기) 이벤트 처리
    /// </summary>
    protected virtual void OnPitchDownInput() { }

    /// <summary>
    /// 1키 - 롤 왼쪽 (기체 왼쪽 기울기) 이벤트 처리
    /// </summary>
    protected virtual void OnRollLeftInput() { }

    /// <summary>
    /// E키 - 롤 오른쪽 (기체 오른쪽 기울기) 이벤트 처리
    /// </summary>
    protected virtual void OnRollRightInput() { }

    // 입력값 접근 유틸리티 메서드들
    /// <summary>
    /// W/S(스로틀), A/D(요) 입력값 반환
    /// </summary>
    protected Vector2 GetMoveInput() => flightInput?.MoveInput ?? Vector2.zero;

    /// <summary>
    /// 마우스 입력값 반환 (조준 시스템용)
    /// </summary>
    protected Vector2 GetLookInput() => flightInput?.LookInput ?? Vector2.zero;

    /// <summary>
    /// Shift키 부스터 입력 상태 반환
    /// </summary>
    protected bool GetBoostInput() => flightInput?.SprintInput ?? false;
}