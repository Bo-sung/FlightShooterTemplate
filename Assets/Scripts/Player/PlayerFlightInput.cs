using UnityEngine;
using UnityEngine.InputSystem;
using System;

/// <summary>
/// 플레이어용 비행 입력 처리 클래스
/// 에이스 컴뱃 스타일 키보드 조작 방식 적용
/// </summary>
public class PlayerFlightInput : MonoBehaviour, IFlightInput
{
    private InputSystem_Actions inputActions;

    // 연속적인 입력값들 (매 프레임 확인)
    /// <summary>
    /// W/S(스로틀), A/D(요) 입력값
    /// </summary>
    public Vector2 MoveInput { get; private set; }
    /// <summary>
    /// 마우스 입력값 (조준 시스템용, 비행 제어와 분리)
    /// </summary>
    public Vector2 LookInput { get; private set; }
    /// <summary>
    /// Shift키 부스터 입력 상태
    /// </summary>
    public bool SprintInput { get; private set; }

    // 비행 제어 이벤트들
    /// <summary>
    /// 마우스 클릭 - 스킬/무기 발사
    /// </summary>
    public event Action OnAttack;
    /// <summary>
    /// Shift키 - 이전 스킬 (부스터와 겸용, canceled 시 발동)
    /// </summary>
    public event Action OnPreviousSkill;
    /// <summary>
    /// 2키 - 다음 스킬
    /// </summary>
    public event Action OnNextSkill;
    /// <summary>
    /// Space키 - 피치 업 (기수 올리기)
    /// </summary>
    public event Action OnAscend;
    /// <summary>
    /// C키 - 피치 다운 (기수 내리기)
    /// </summary>
    public event Action OnDescend;
    /// <summary>
    /// 1키 - 롤 왼쪽 (기체 왼쪽 기울기)
    /// </summary>
    public event Action OnRollLeft;
    /// <summary>
    /// E키 - 롤 오른쪽 (기체 오른쪽 기울기)
    /// </summary>
    public event Action OnRollRight;

    private void Awake()
    {
        inputActions = new InputSystem_Actions();
    }

    private void OnEnable()
    {
        inputActions.Player.Enable();

        // 순간적인 버튼 입력들 - 이벤트 방식
        inputActions.Player.Attack.performed += _ => OnAttack?.Invoke();
        inputActions.Player.Next.performed += _ => OnNextSkill?.Invoke();           // 2키
        inputActions.Player.Jump.performed += _ => OnAscend?.Invoke();             // Space
        inputActions.Player.Crouch.performed += _ => OnDescend?.Invoke();          // C
        inputActions.Player.Previous.performed += _ => OnRollLeft?.Invoke();       // 1키
        inputActions.Player.Interact.performed += _ => OnRollRight?.Invoke();      // E키

        // Shift는 부스터와 스킬 변경 겸용 (짧게 누르면 스킬 변경)
        inputActions.Player.Sprint.performed += _ => SprintInput = true;
        inputActions.Player.Sprint.canceled += OnSprintReleased;
    }

    private void OnDisable()
    {
        inputActions.Player.Disable();
    }

    private void Update()
    {
        // 연속적인 입력값들 매 프레임 업데이트
        Vector2 rawMoveInput = inputActions.Player.Move.ReadValue<Vector2>();

        // W/S를 스로틀(-1~1), A/D를 요(-1~1)로 해석
        MoveInput = new Vector2(rawMoveInput.x, rawMoveInput.y); // x=요, y=스로틀

        // 마우스는 조준 시스템용 (비행 제어와 분리)
        LookInput = inputActions.Player.Look.ReadValue<Vector2>();
    }

    /// <summary>
    /// Shift키를 짧게 눌렀다 뗐을 때 이전 스킬로 처리
    /// </summary>
    private void OnSprintReleased(InputAction.CallbackContext context)
    {
        SprintInput = false;

        // 짧게 눌렀다 뗀 경우 스킬 변경으로 처리 (0.3초 이하)
        if (context.duration < 0.3f)
        {
            OnPreviousSkill?.Invoke();
        }
    }

    private void OnDestroy()
    {
        inputActions?.Dispose();
    }
}