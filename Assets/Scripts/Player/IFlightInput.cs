using UnityEngine;
using System;

public interface IFlightInput
{
    // 연속적인 입력값들 (매 프레임 확인)
    /// <summary>
    /// W/S - 스로틀 가속/감속, A/D - 요(좌우 회전)
    /// </summary>
    Vector2 MoveInput { get; }
    /// <summary>
    /// 마우스 - 독립적인 조준 시스템 (비행 제어와 분리)
    /// </summary>
    Vector2 LookInput { get; }
    /// <summary>
    /// Shift - 부스터/고속 비행
    /// </summary>
    bool SprintInput { get; }

    // 비행 시뮬레이션 관련 순간적인 입력 이벤트들
    /// <summary>
    /// 마우스 클릭 - 스킬/무기 발사
    /// </summary>
    event Action OnAttack;
    /// <summary>
    /// Shift키 - 이전 스킬
    /// </summary>
    event Action OnPreviousSkill;
    /// <summary>
    /// 2키 - 다음 스킬
    /// </summary>
    event Action OnNextSkill;
    /// <summary>
    /// Space - 피치 업 (기수 올리기)
    /// </summary>
    event Action OnAscend;
    /// <summary>
    /// C - 피치 다운 (기수 내리기)
    /// </summary>
    event Action OnDescend;
    /// <summary>
    /// 1키 - 롤 왼쪽 (기체 왼쪽 기울기)
    /// </summary>
    event Action OnRollLeft;
    /// <summary>
    /// E - 롤 오른쪽 (기체 오른쪽 기울기)
    /// </summary>
    event Action OnRollRight;
}