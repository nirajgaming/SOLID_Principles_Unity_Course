using UnityEngine;
using UnityEngine.UI;

public class HealthSystem : MonoBehaviour, IDamageable
{
    public int health = 100;
    public TankEngine currentTankEngine;

    public Image healthProgressBar;

    public void TakeDamage(int damage)
    {
        health -= damage;
        CheckStatus();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.P))
            TakeDamage(20);
    }

    void CheckStatus()
    {
        if (health <= 0)
        {
            // Write logic here if it is completely damaged
            currentTankEngine.TankIsDead();
        }

        float currentProgressBarValue = (float)health / 100;
        if (currentProgressBarValue < 0)
            currentProgressBarValue = 0;
        healthProgressBar.fillAmount = currentProgressBarValue;
    }
}
