using UnityEngine;

public class VariableVelocityTool
{
    // Attributes
    private readonly IAttribute _movementSpeed;

    // Properties
    public float CurrentSpeed { get; private set; }
    public float AccelerationRate { get; private set; } = 0f;

    // Constructor
    public VariableVelocityTool(IAttribute movementSpeed, float starterSpeed)
    {
        _movementSpeed = movementSpeed;
        CurrentSpeed = starterSpeed;
    }

    // Velocity Functions
    /// <summary>
    /// Use on Update or FixedUpdate.
    /// </summary>
    public void UpdateSpeed()
    {
        CurrentSpeed += Time.deltaTime * AccelerationRate;
        CurrentSpeed = Mathf.Clamp(CurrentSpeed, 0f, _movementSpeed.Value);
    }

    /// <summary>
    /// Multiplies direction times current speed.
    /// </summary>
    public Vector2 GetVelocity(Vector2 velocityDirection)
    {
        return velocityDirection * CurrentSpeed;
    }

    public void SetAccelerationRate(float duration, bool isDecceleration = false)
    {
        AccelerationRate = _movementSpeed.Value / duration;
        if (isDecceleration) AccelerationRate *= -1;
    }
}
