using UnityEngine;

public class LightDroneMovement : DroneMovement, IMoveForward
{
    public void MoveForward(float moveInputValue)
    {
        movementObject.Translate(Vector2.up * moveInputValue * moveSpeed * Time.deltaTime);
    }
}
