using UnityEngine;
using UnityEngine.InputSystem;

public class TankRotation : MonoBehaviour
{
    public Transform aimRotationObject;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        Aim();
    }

    void Aim()
    {
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector2 direction = mousePos - transform.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90;
        aimRotationObject.rotation = Quaternion.Euler(0, 0, angle);
    }
}
