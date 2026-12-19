using UnityEngine;

public interface IMovement
{
    Vector2 Velocity { get; }
    Vector2 LastVelocity { get; }
}
