using UnityEngine;
using System;

/// <summary>
/// AI용 비행 입력 처리 클래스
/// AI 로직에서 직접 입력값을 설정하여 비행체 제어
/// </summary>
public class AIFlightInput : MonoBehaviour, IFlightInput
{
    // 연속적인 입력값들 (AI가 직접 설정)
    /// <summary>
    /// W/S(스로틀), A/D(요) 입력값 - AI가 타겟 추적 등을 위해 설정
    /// </summary>
    public Vector2 MoveInput { get; set; }
    /// <summary>
    /// 조준 방향 입력값 - AI가 타겟 위치 등을 기반으로 설정
    /// </summary>
    public Vector2 LookInput { get; set; }
    /// <summary>
    /// 부스터 사용 여부 - AI가 상황에 따라 설정
    /// </summary>
    public bool SprintInput { get; set; }

    // 비행 제어 이벤트들
    /// <summary>
    /// AI가 공격 명령을 내릴 때 발동
    /// </summary>
    public event Action OnAttack;
    /// <summary>
    /// AI가 스킬을 변경할 때 발동
    /// </summary>
    public event Action OnPreviousSkill;
    /// <summary>
    /// AI가 스킬을 변경할 때 발동
    /// </summary>
    public event Action OnNextSkill;
    /// <summary>
    /// AI가 급상승 기동을 실행할 때 발동
    /// </summary>
    public event Action OnAscend;
    /// <summary>
    /// AI가 급하강 기동을 실행할 때 발동
    /// </summary>
    public event Action OnDescend;
    /// <summary>
    /// AI가 좌측 롤 기동을 실행할 때 발동
    /// </summary>
    public event Action OnRollLeft;
    /// <summary>
    /// AI가 우측 롤 기동을 실행할 때 발동
    /// </summary>
    public event Action OnRollRight;

    // AI가 필요에 따라 이벤트를 발생시키는 메서드들
    /// <summary>
    /// AI가 공격을 실행할 때 호출
    /// </summary>
    public void TriggerAttack() => OnAttack?.Invoke();

    /// <summary>
    /// AI가 스킬을 변경할 때 호출
    /// </summary>
    /// <param name="next">true면 다음 스킬, false면 이전 스킬</param>
    public void TriggerSkillSwitch(bool next)
    {
        if (next) OnNextSkill?.Invoke();
        else OnPreviousSkill?.Invoke();
    }

    /// <summary>
    /// AI가 급상승 기동을 실행할 때 호출
    /// </summary>
    public void TriggerPitchUp() => OnAscend?.Invoke();

    /// <summary>
    /// AI가 급하강 기동을 실행할 때 호출
    /// </summary>
    public void TriggerPitchDown() => OnDescend?.Invoke();

    /// <summary>
    /// AI가 좌측 롤 기동을 실행할 때 호출
    /// </summary>
    public void TriggerRollLeft() => OnRollLeft?.Invoke();

    /// <summary>
    /// AI가 우측 롤 기동을 실행할 때 호출
    /// </summary>
    public void TriggerRollRight() => OnRollRight?.Invoke();

    /// <summary>
    /// AI가 타겟을 향한 요/스로틀 입력을 설정
    /// </summary>
    /// <param name="yaw">요 입력 (-1~1)</param>
    /// <param name="throttle">스로틀 입력 (-1~1)</param>
    public void SetMoveInput(float yaw, float throttle)
    {
        MoveInput = new Vector2(yaw, throttle);
    }

    /// <summary>
    /// AI가 조준 방향을 설정
    /// </summary>
    /// <param name="aimDirection">조준 방향 벡터</param>
    public void SetLookInput(Vector2 aimDirection)
    {
        LookInput = aimDirection;
    }

    /// <summary>
    /// AI가 부스터 사용 여부를 설정
    /// </summary>
    /// <param name="useBoost">부스터 사용 여부</param>
    public void SetBoostInput(bool useBoost)
    {
        SprintInput = useBoost;
    }
}