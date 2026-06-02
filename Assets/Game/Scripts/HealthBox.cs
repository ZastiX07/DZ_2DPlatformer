using UnityEngine;

public class HealthBox : MonoBehaviour
{
    [SerializeField] private float _value = 100f;

    public float Value => _value;

    public void Collect(Fighter fighter)
    {
        if (fighter != null)
        {
            fighter.Heal(_value);
            Debug.Log($"Вылечился на {_value}");
            Destroy(gameObject);
        }
    }
}