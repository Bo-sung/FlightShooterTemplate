using UnityEngine;

/// <summary>
/// 미사일 타입 비행체 컨트롤러 - 순수 비행만, 짐벌락 해결
/// </summary>
public class MissileFlightController : FlightController
{
    [Header("Movement Settings")]
    /// <summary>
    /// 기본 직진 추력 (항상 적용)
    /// </summary>
    [SerializeField] private float baseForwardThrust = 1500f;
    /// <summary>
    /// 스로틀 입력에 따른 추가 추력
    /// </summary>
    [SerializeField] private float additionalThrust = 500f;

    protected override void Awake()
    {
        base.Awake();

        this.maxSpeed = 80f;
        this.maxBoostSpeed = 80f;
        this.maxAngularSpeed = 8f;
        this.angularAcceleration = 15f;

        rb.angularDamping = 3f;
        rb.linearDamping = 1f;
        rb.useGravity = false;
    }

    protected override void HandleFlightInput()
    {
        HandleMovement();
        HandleRotation();
    }

    /// <summary>
    /// 기본 직진 + 스로틀 추가 추력
    /// </summary>
    private void HandleMovement()
    {
        Vector3 forwardThrust = transform.forward * baseForwardThrust;

        float throttleInput = GetThrottleInput();
        if (Mathf.Abs(throttleInput) > 0.1f)
        {
            Vector3 additionalForwardThrust = transform.forward * throttleInput * additionalThrust;
            forwardThrust += additionalForwardThrust;
        }

        rb.AddForce(forwardThrust);
    }

    /// <summary>
    /// 쿼터니언 기반 회전으로 짐벌락 해결
    /// </summary>
    private void HandleRotation()
    {
        Debug.Log($"Origin : {rb.angularVelocity}");
        float pitchInput = GetPitchInput();
        float yawInput = GetYawInput();
        float rollInput = GetRollInput();

        // 입력값을 각도로 변환 (프레임 독립적)
        float deltaTime = Time.fixedDeltaTime;
        float pitchAngle = pitchInput * maxAngularSpeed * deltaTime;
        float yawAngle = yawInput * maxAngularSpeed * deltaTime;
        float rollAngle = rollInput * maxAngularSpeed * deltaTime;

        // 각 축별 회전 쿼터니언 생성 (로컬 좌표계 기준)
        Quaternion pitchRotation = Quaternion.AngleAxis(pitchAngle * Mathf.Rad2Deg, Vector3.right);
        Quaternion yawRotation = Quaternion.AngleAxis(yawAngle * Mathf.Rad2Deg, Vector3.up);
        Quaternion rollRotation = Quaternion.AngleAxis(rollAngle * Mathf.Rad2Deg, Vector3.forward);

        // 회전 순서: Roll -> Pitch -> Yaw (항공기 표준)
        Quaternion combinedRotation = yawRotation * pitchRotation * rollRotation;

        // 현재 회전에서 목표 회전으로의 차이 계산
        Quaternion currentRotation = transform.rotation;
        Quaternion targetRotation = currentRotation * combinedRotation;

        // 쿼터니언 차이를 각속도로 변환
        Quaternion rotationDiff = targetRotation * Quaternion.Inverse(currentRotation);

        // 쿼터니언을 축-각도 표현으로 변환
        rotationDiff.ToAngleAxis(out float angle, out Vector3 axis);

        // 각도를 -180~180 범위로 정규화
        if (angle > 180f) angle -= 360f;

        // 목표 각속도 계산
        Vector3 targetAngularVelocity = axis * (angle * Mathf.Deg2Rad / deltaTime);

        // NaN 체크
        if (float.IsNaN(targetAngularVelocity.x) || float.IsNaN(targetAngularVelocity.y) || float.IsNaN(targetAngularVelocity.z))
        {
            targetAngularVelocity = Vector3.zero;
        }

        // 현재 각속도와의 차이 계산 및 토크 적용
        Vector3 angularVelocityError = targetAngularVelocity - rb.angularVelocity;
        rb.AddTorque(angularVelocityError * angularAcceleration, ForceMode.Acceleration);

        Debug.Log($"Result : {rb.angularVelocity}");
    }
}