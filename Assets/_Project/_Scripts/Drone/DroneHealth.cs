using UnityEngine;

public class DroneHealth : MonoBehaviour, IDamageable
{
    public void TakeDamage(int damage)
    {
        TankGameEvents.OnDroneDamaged?.Invoke();
        Destroy(this.gameObject);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        IDamageable damageable = collision.gameObject.GetComponent<IDamageable>();

        if (damageable != null)
        {

            damageable.TakeDamage(100);
            Destroy(this.gameObject);
        }
    }
}
