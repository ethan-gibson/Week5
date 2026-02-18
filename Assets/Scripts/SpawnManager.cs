using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    [SerializeField] private List<Transform> spawnPoints = new();
    [SerializeField] private NpcCar npcCarPrefab;
    [SerializeField] private GameObject powerUpPrefab;
    [SerializeField] private int spawnCooldown;

    private void Awake()
    {
        StartCoroutine(spawnerCoroutine());
    }

    private IEnumerator spawnerCoroutine()
    {
        var _spawnPoint = UnityEngine.Random.Range(0, spawnPoints.Count);
        var _choice = UnityEngine.Random.Range(0, 100);
        if (_choice < 90)
        {
            Instantiate(npcCarPrefab, spawnPoints[_spawnPoint].position, Quaternion.identity);
        }
        else
        {
            Instantiate(powerUpPrefab, spawnPoints[_spawnPoint].position, Quaternion.identity);
        }
        yield return new WaitForSeconds(spawnCooldown);
        StartCoroutine(spawnerCoroutine());
    }

    private void OnDestroy()
    {
        StopAllCoroutines();
    }
}
