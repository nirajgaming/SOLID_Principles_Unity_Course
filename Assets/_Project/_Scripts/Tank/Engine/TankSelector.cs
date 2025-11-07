using UnityEngine;

public class TankSelector : MonoBehaviour
{
    [SerializeField]
    TankEngine lightTankEngine;

    [SerializeField]
    TankEngine heavyTankEngine;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        DisableAllEngines();
        lightTankEngine.StartEngine();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.L))
        {
            DisableAllEngines();
            lightTankEngine.StartEngine();
        }

        if (Input.GetKeyDown(KeyCode.H))
        {
            DisableAllEngines();
            heavyTankEngine.StartEngine();
        }
    }

    void DisableAllEngines()
    {
        lightTankEngine.StopEngine();
        heavyTankEngine.StopEngine();
    }
}
