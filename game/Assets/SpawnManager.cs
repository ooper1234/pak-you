using System;
using UnityEngine;
using Random = UnityEngine.Random;

public class SpawnManager : MonoBehaviour
{
    public GameObject enemyPrefab;
    public int enemy = 4;
    private int _enemycount;

    private float _spawnrange = 9;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void Start()
    {
        SpawnEnemyWave(enemy);
    }

    private void SpawnEnemyWave(int enemiesToSpawn)
    {
        for (int i = 0; i < enemiesToSpawn; i++)
        {
            Instantiate(enemyPrefab, GenerateEnemy(), enemyPrefab.transform.rotation);
        }
    }

    // Update is called once per frame
    private void Update()
    {
        
    }

    private Vector3 GenerateEnemy()
    {
        float spawnPosX = Random.Range(-_spawnrange, _spawnrange);
        float spawnPosZ = Random.Range(-_spawnrange, _spawnrange);
        Vector3 randomPos = new Vector3(spawnPosX, 0, spawnPosZ);
        return randomPos;
    }

    public void CountEnemies()
    {
        _enemycount = FindObjectsOfType<Enemy>().Length;
        if (_enemycount == 1)
        {
            enemy++;
            SpawnEnemyWave(enemy);
        }
    }
}
