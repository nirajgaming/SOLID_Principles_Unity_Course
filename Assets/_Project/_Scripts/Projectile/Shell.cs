using UnityEngine;

public class Shell : MonoBehaviour
{
    public int damageValue;
    void OnCollisionEnter2D(Collision2D collision)
    {
        IDamageable damageable = collision.gameObject.GetComponent<IDamageable>();

        if (damageable != null)
        {
            damageable.TakeDamage(damageValue);
            Destroy(this.gameObject);
        }
    }

    void OBecameInvisible()
    {
        Destroy(this.gameObject);
    }
}
