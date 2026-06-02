using UnityEngine;

public class SpawnerHealthBox : MonoBehaviour
{
    [SerializeField] private float _distance = 5f;
    [SerializeField] private HealthBox _healthBoxPrefab;
    [SerializeField] private int _count = 5;

    private void Start()
    {
        Spawn();
    }

    private void Spawn()
    {
        for (int i = 0; i < _count; i++)
            Instantiate(_healthBoxPrefab, RandomDistanceSpawn(), Quaternion.identity);
    }

    private Vector3 RandomDistanceSpawn()
    {
        float position = Random.Range(-_distance, _distance);
        Vector3 distance = new Vector3(position, 0, 0);

        return distance;
    }
}
