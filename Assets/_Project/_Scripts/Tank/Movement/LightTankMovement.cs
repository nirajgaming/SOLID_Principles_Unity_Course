using UnityEngine;

public class LightTankMovement : TankMovement, IMoveForward, IMoveBackward
{
    public void MoveBackward(float moveInputValue)
    {
        movementObject.Translate(Vector2.up * moveInputValue * moveSpeed * Time.deltaTime);
    }

    public void MoveForward(float moveInputValue)
    {
        movementObject.Translate(Vector2.up * moveInputValue * moveSpeed * Time.deltaTime);
    }
}
