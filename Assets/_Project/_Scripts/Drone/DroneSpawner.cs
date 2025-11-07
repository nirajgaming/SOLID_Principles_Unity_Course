using System.Collections.Generic;
using UnityEngine;

public class DroneSpawner : MonoBehaviour
{
    public List<Transform> spwanPoints = new List<Transform>();
    public GameObject dronePrefab;

    public float repititionInterval;

    void OnEnable()
    {
        TankGameEvents.OnGameStarted += StartSpawning;
        TankGameEvents.OnGameEnded += StopSpawning;
    }

    private void OnDisable()
    {
        TankGameEvents.OnGameStarted -= StartSpawning;
        TankGameEvents.OnGameEnded -= StopSpawning;

    }

    void StartSpawning()
    {
        InvokeRepeating("PickRandomSpawnPoint", 0.5f, repititionInterval);
    }

    void StopSpawning()
    {
        CancelInvoke("PickRandomSpawnPoint");
    }

    void PickRandomSpawnPoint()
    {
        int randomIndex = Random.Range(0, spwanPoints.Count);
        SpawnDronePrefab(spwanPoints[randomIndex]);
    }

    void SpawnDronePrefab(Transform spwanPoint)
    {
        GameObject drone = Instantiate(dronePrefab, spwanPoint.position, spwanPoint.rotation);
    }
}
