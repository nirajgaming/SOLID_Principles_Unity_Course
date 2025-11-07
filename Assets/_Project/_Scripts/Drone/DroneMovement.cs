using UnityEngine;

public class DroneMovement : MonoBehaviour
{
    public Transform movementObject;
    public float moveSpeed;

    IMoveForward moveForward;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        moveForward = this as IMoveForward;
    }

    // Update is called once per frame
    void Update()
    {
        Move();
    }

    void Move()
    {
        // move tank forward
        moveForward?.MoveForward(1);
    }
}
