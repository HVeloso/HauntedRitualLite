using UnityEngine;

public class VariableVelocityTool
{
    private readonly IAttribute _movementSpeed;

    public float CurrentSpeed { get; private set; }
    public float AccelerationRate { get; private set; } = 0f;

    public VariableVelocityTool(IAttribute movementSpeed, float starterSpeed)
    {
        _movementSpeed = movementSpeed;
        CurrentSpeed = starterSpeed;
    }

    public Vector2 GetUpdatedVelocity(Vector2 velocityDirection)
    {
        return velocityDirection * CurrentSpeed;
    }

    public void UpdateSpeed()
    {
        CurrentSpeed += Time.deltaTime * AccelerationRate;
        CurrentSpeed = Mathf.Clamp(CurrentSpeed, 0f, _movementSpeed.Value);
    }

    public void SetAccelerationRate(float duration, bool isDecceleration = false)
    {
        AccelerationRate = _movementSpeed.Value / duration;
        
        if (isDecceleration) AccelerationRate *= -1;
    }
}
