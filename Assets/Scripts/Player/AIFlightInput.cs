using UnityEngine;
using System;

/// <summary>
/// 새로운 입력 시스템에 맞는 AI용 비행 입력 처리 클래스
/// AI 로직에 의해 입력값이 설정되어 비행체를 제어
/// </summary>
public class AIFlightInput : MonoBehaviour, IFlightInput
{
    // 비행 관련 입력값 (AI에 의해 설정)
    /// <summary>
    /// 피치 입력값 (-1~1)
    /// </summary>
    public float PitchInput { get; set; }
    /// <summary>
    /// 요 입력값 (-1~1)
    /// </summary>
    public float YawInput { get; set; }
    /// <summary>
    /// 롤 입력값 (-1~1)
    /// </summary>
    public float RollInput { get; set; }
    /// <summary>
    /// 스로틀 입력값 (-1~1)
    /// </summary>
    public float ThrottleInput { get; set; }
    /// <summary>
    /// 시선 이동 입력값
    /// </summary>
    public Vector2 LookInput { get; set; }

    // 상태 확인용 프로퍼티들
    public bool IsAttacking { get; private set; }
    public bool IsZooming { get; private set; }
    public bool IsUsingSkill { get; private set; }

    // 공격 관련 이벤트들
    public event Action OnAttackStarted;
    public event Action OnAttackHeld;
    public event Action OnAttackReleased;

    // 줌 관련 이벤트들
    public event Action OnZoomStarted;
    public event Action OnZoomReleased;

    // 스킬 관련 이벤트들
    public event Action OnNextSkill;
    public event Action OnPreviousSkill;
    public event Action OnUseSkillStarted;
    public event Action OnUseSkillHeld;
    public event Action OnUseSkillReleased;

    // AI에 의해 호출될 트리거 메서드들

    // 공격 제어
    /// <summary>
    /// AI가 공격을 시작할 때 호출
    /// </summary>
    public void StartAttack()
    {
        if (!IsAttacking)
        {
            IsAttacking = true;
            OnAttackStarted?.Invoke();
        }
    }

    /// <summary>
    /// AI가 공격을 유지할 때 호출 (Update에서 호출)
    /// </summary>
    public void ContinueAttack()
    {
        if (IsAttacking)
        {
            OnAttackHeld?.Invoke();
        }
    }

    /// <summary>
    /// AI가 공격을 중단할 때 호출
    /// </summary>
    public void StopAttack()
    {
        if (IsAttacking)
        {
            IsAttacking = false;
            OnAttackReleased?.Invoke();
        }
    }

    // 줌 제어
    /// <summary>
    /// AI가 줌을 시작할 때 호출
    /// </summary>
    public void StartZoom()
    {
        if (!IsZooming)
        {
            IsZooming = true;
            OnZoomStarted?.Invoke();
        }
    }

    /// <summary>
    /// AI가 줌을 해제할 때 호출
    /// </summary>
    public void StopZoom()
    {
        if (IsZooming)
        {
            IsZooming = false;
            OnZoomReleased?.Invoke();
        }
    }

    // 스킬 제어
    /// <summary>
    /// AI가 스킬 사용을 시작할 때 호출
    /// </summary>
    public void StartUsingSkill()
    {
        if (!IsUsingSkill)
        {
            IsUsingSkill = true;
            OnUseSkillStarted?.Invoke();
        }
    }

    /// <summary>
    /// AI가 스킬 사용을 유지할 때 호출 (Update에서 호출)
    /// </summary>
    public void ContinueUsingSkill()
    {
        if (IsUsingSkill)
        {
            OnUseSkillHeld?.Invoke();
        }
    }

    /// <summary>
    /// AI가 스킬 사용을 중단할 때 호출
    /// </summary>
    public void StopUsingSkill()
    {
        if (IsUsingSkill)
        {
            IsUsingSkill = false;
            OnUseSkillReleased?.Invoke();
        }
    }

    /// <summary>
    /// AI가 스킬을 전환할 때 호출
    /// </summary>
    /// <param name="next">true면 다음 스킬, false면 이전 스킬</param>
    public void TriggerSkillSwitch(bool next)
    {
        if (next) OnNextSkill?.Invoke();
        else OnPreviousSkill?.Invoke();
    }

    // AI 제어 메서드들

    /// <summary>
    /// AI의 모든 비행 입력을 한번에 설정
    /// </summary>
    /// <param name="pitch">피치 입력 (-1~1)</param>
    /// <param name="yaw">요 입력 (-1~1)</param>
    /// <param name="roll">롤 입력 (-1~1)</param>
    /// <param name="throttle">스로틀 입력 (-1~1)</param>
    public void SetFlightInputs(float pitch, float yaw, float roll, float throttle)
    {
        PitchInput = Mathf.Clamp(pitch, -1f, 1f);
        YawInput = Mathf.Clamp(yaw, -1f, 1f);
        RollInput = Mathf.Clamp(roll, -1f, 1f);
        ThrottleInput = Mathf.Clamp(throttle, -1f, 1f);
    }

    /// <summary>
    /// AI의 시선 방향을 설정
    /// </summary>
    /// <param name="aimDirection">조준 방향 벡터</param>
    public void SetLookInput(Vector2 aimDirection)
    {
        LookInput = aimDirection;
    }

    /// <summary>
    /// AI가 타겟을 향해 회전하도록 입력 설정
    /// </summary>
    /// <param name="targetDirection">타겟 방향 (월드 좌표)</param>
    /// <param name="currentForward">현재 전방 벡터</param>
    /// <param name="maxInputStrength">최대 입력 강도 (0~1)</param>
    public void SetInputsTowardTarget(Vector3 targetDirection, Vector3 currentForward, float maxInputStrength = 1f)
    {
        Vector3 directionToTarget = targetDirection.normalized;
        Vector3 currentDirection = currentForward.normalized;

        // 두 벡터간의 회전 필요량 계산
        Vector3 cross = Vector3.Cross(currentDirection, directionToTarget);
        float dot = Vector3.Dot(currentDirection, directionToTarget);

        // 피치 (상하)
        float pitchError = Vector3.Dot(cross, transform.right);
        PitchInput = Mathf.Clamp(pitchError * maxInputStrength, -1f, 1f);

        // 요 (좌우)
        float yawError = Vector3.Dot(cross, transform.up);
        YawInput = Mathf.Clamp(yawError * maxInputStrength, -1f, 1f);

        // 롤은 기본적으로 0 (필요시 별도 로직 추가)
        RollInput = 0f;
    }

    /// <summary>
    /// 모든 입력을 초기화
    /// </summary>
    public void ResetAllInputs()
    {
        PitchInput = 0f;
        YawInput = 0f;
        RollInput = 0f;
        ThrottleInput = 0f;
        LookInput = Vector2.zero;

        StopAttack();
        StopZoom();
        StopUsingSkill();
    }

    private void Update()
    {
        // 지속적인 액션들을 매 프레임 호출
        ContinueAttack();
        ContinueUsingSkill();
    }
}