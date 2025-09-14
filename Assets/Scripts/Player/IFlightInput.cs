using UnityEngine;
using System;

public interface IFlightInput
{
    // 비행 관련 입력값들
    float PitchInput { get; }
    float YawInput { get; }
    float RollInput { get; }
    float ThrottleInput { get; }
    Vector2 LookInput { get; }

    // 공격 관련 이벤트들 (입력 시간에 따라 구분)
    /// <summary>
    /// 공격 버튼을 누른 순간
    /// </summary>
    event Action OnAttackStarted;
    /// <summary>
    /// 공격 버튼을 누르고 있는 동안 (매 프레임)
    /// </summary>
    event Action OnAttackHeld;
    /// <summary>
    /// 공격 버튼을 뗀 순간
    /// </summary>
    event Action OnAttackReleased;

    // 줌 관련 이벤트들
    event Action OnZoomStarted;
    event Action OnZoomReleased;

    // 스킬 관련 이벤트들
    event Action OnNextSkill;
    event Action OnPreviousSkill;
    /// <summary>
    /// 스킬 사용 버튼을 누른 순간
    /// </summary>
    event Action OnUseSkillStarted;
    /// <summary>
    /// 스킬 사용 버튼을 누르고 있는 동안
    /// </summary>
    event Action OnUseSkillHeld;
    /// <summary>
    /// 스킬 사용 버튼을 뗀 순간
    /// </summary>
    event Action OnUseSkillReleased;

    // 입력 상태 확인용 프로퍼티
    bool IsAttacking { get; }
    bool IsZooming { get; }
    bool IsUsingSkill { get; }
}