using UnityEngine;

public class TankMovement : MonoBehaviour
{
    public Transform movementObject;
    public float moveSpeed;

    IMoveForward moveForward;
    IMoveBackward moveBackward;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        moveForward = this as IMoveForward;
        moveBackward = this as IMoveBackward;
    }

    // Update is called once per frame
    void Update()
    {
        Move();
    }

    void Move()
    {
        float moveInput = Input.GetAxis("Vertical");

        if (moveInput > 0)
        {
            // move tank forward
            moveForward?.MoveForward(moveInput);
        }
        else if (moveInput < 0)
        {
            // move tank backward
            moveBackward?.MoveBackward(moveInput);
        }
    }
}
