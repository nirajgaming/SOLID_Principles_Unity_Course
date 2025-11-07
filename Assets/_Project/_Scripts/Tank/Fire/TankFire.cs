using UnityEngine;

public class TankFire : MonoBehaviour
{
    public MonoBehaviour projectileComponent;
    private IProjectile projectile;
    public Transform firePoint;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        projectile = projectileComponent as IProjectile;
        if (projectile == null)
        {
            Debug.LogError("Iprojectile interface is not assigned to the Projectile");
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
            Fire();
    }

    void Fire()
    {
        TankGameEvents.OnProjectileFired?.Invoke();
        projectile.Fire(firePoint);
    }
}
