using System.Collections;
using UnityEngine;

public class SpawnerCoin : MonoBehaviour
{
    private const int MaxSpawn = 3;
    private const int MinSpawn = 1;

    [SerializeField] private CoinPool _pool;
    [SerializeField] private Vector2 _spawnAreaSize = new Vector2(4f, 4f);

    private float _cooldown = 1.5f;

    private void Start()
    {
        StartCoroutine(Spawn());
    }

    private IEnumerator Spawn()
    {
        WaitForSeconds cooldown = new WaitForSeconds(_cooldown);

        while (true)
        {
            int spawnCount = Random.Range(MinSpawn, MaxSpawn + 1);

            for (int i = 0; i < spawnCount; i++)
            {
                Vector3 spawnPosition = GetRandomSpawnPosition();
                Coin coin = _pool.GetObject(spawnPosition, Quaternion.identity);
            }

            yield return cooldown;
        }
    }

    private Vector2 GetRandomSpawnPosition()
    {
        float positionX = Random.Range(-_spawnAreaSize.x, _spawnAreaSize.x);
        float positionY = Random.Range(-_spawnAreaSize.y, _spawnAreaSize.y);

        Vector2 randomPosition = new Vector2(positionX, positionY);

        return randomPosition;
    }
}
