using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip tankDamagedSound;
    public AudioClip droneDamagedSound;
    public AudioClip projectileFiredSound;
    void OnEnable()
    {
        SubscribeEvents();
    }

    void OnDisable()
    {
        UnsubscribeEvents();
    }

    void SubscribeEvents()
    {
        TankGameEvents.OnProjectileFired += PlayProjectileFiredSound;
        TankGameEvents.OnTankDamaged += PlayTankDamagedSound;
        TankGameEvents.OnDroneDamaged += PlayDroneDamagedSound;
    }

    void UnsubscribeEvents()
    {
        TankGameEvents.OnProjectileFired -= PlayProjectileFiredSound;
        TankGameEvents.OnTankDamaged -= PlayTankDamagedSound;
        TankGameEvents.OnDroneDamaged -= PlayDroneDamagedSound;
    }

    void PlayProjectileFiredSound()
    {
        audioSource.clip = projectileFiredSound;
        audioSource.Play();
    }

    void PlayTankDamagedSound()
    {
        audioSource.clip = tankDamagedSound;
        audioSource.Play();
    }

    void PlayDroneDamagedSound()
    {
        audioSource.clip = droneDamagedSound;
        audioSource.Play();
    }
}
