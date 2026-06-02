using UnityEngine;

public class Attacker : MonoBehaviour
{
    [SerializeField] private float _damage = 10f;

    public float Damage => _damage;

    public void Attack(Healther healther)
    {
        if (healther != null)
            healther.TakeDamage(_damage);
    }
}