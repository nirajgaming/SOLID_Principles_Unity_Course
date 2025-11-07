using UnityEngine;
using UnityEngine.SceneManagement;

public class TankEngine : MonoBehaviour
{
    [SerializeField]
    TankMovement tankMovement;

    [SerializeField]
    TankRotation tankRotation;

    [SerializeField]
    TankFire tankFire;

    EngineStatus currentEngineStatus;

    void Start()
    {
        currentEngineStatus = EngineStatus.Operatable;
    }

    public void StartEngine()
    {
        if (currentEngineStatus == EngineStatus.InOpearable)
            return;

        if (tankMovement != null)
            tankMovement.enabled = true;

        if (tankRotation != null)
            tankRotation.enabled = true;

        if (tankFire != null)
            tankFire.enabled = true;
    }

    public void StopEngine()
    {
        if (currentEngineStatus == EngineStatus.InOpearable)
            return;

        if (tankMovement != null)
            tankMovement.enabled = false;

        if (tankRotation != null)
            tankRotation.enabled = false;

        if (tankFire != null)
            tankFire.enabled = false;
    }

    public void TankIsDead()
    {
        StopEngine();
        currentEngineStatus = EngineStatus.InOpearable;
        TankGameEvents.OnTankDamaged?.Invoke();
    }

    public EngineStatus GetCurrentStatus()
    {
        return currentEngineStatus;
    }
}

public enum EngineStatus
{
    Operatable,
    InOpearable
}
