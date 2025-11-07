using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public List<TankEngine> allTankEngines = new List<TankEngine>();

    void OnEnable()
    {
        TankGameEvents.OnTankDamaged += CheckIfAnyTankLeft;
    }

    void OnDisable()
    {
        TankGameEvents.OnTankDamaged -= CheckIfAnyTankLeft;
    }

    void CheckIfAnyTankLeft()
    {
        bool ifGameOver = true;

        for (int i = 0; i < allTankEngines.Count; i++)
        {
            if (allTankEngines[i].GetCurrentStatus() == EngineStatus.Operatable)
            {
                ifGameOver = false;
                break;
            }
        }

        if (ifGameOver)
        {
            TankGameEvents.OnGameEnded?.Invoke();
        }
    }
}
