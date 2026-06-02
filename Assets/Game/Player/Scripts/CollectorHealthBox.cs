using UnityEngine;

public class CollectorHealthBox : MonoBehaviour
{
    [SerializeField] private Healther _targetHealther;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent(out HealthBox healthBox))
        {
            if (_targetHealther != null)
            {
                _targetHealther.Heal(healthBox.Value);
                healthBox.Collect();
                Debug.Log($"{name} собрал аптечку. Здоровье цели: {_targetHealther.Health}");
            }
        }
    }

    private void Start()
    {
        if (_targetHealther == null)
            _targetHealther = GetComponent<Healther>();
    }
}