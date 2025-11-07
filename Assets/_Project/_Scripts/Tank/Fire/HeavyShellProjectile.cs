using UnityEngine;

public class HeavyShellProjectile : MonoBehaviour, IProjectile
{
    public GameObject shellPrefab;
    public float fireSpeed;

    public void Fire(Transform firePoint)
    {
        GameObject projectile = Instantiate(shellPrefab, firePoint.position, firePoint.rotation);
        projectile.GetComponent<Rigidbody2D>().AddForce(firePoint.up * fireSpeed, ForceMode2D.Impulse);
    }
}
