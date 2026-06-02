using UnityEngine;

public class HealthBox : MonoBehaviour
{
    [SerializeField] private float _value = 100f;

    public float Value => _value;

    public void Collect()
    {
        Destroy(gameObject);
    }
}