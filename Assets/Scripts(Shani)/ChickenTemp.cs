using UnityEngine;

public class ChickenTemp : MonoBehaviour, IDamagable
{
    [SerializeField] private int hp;
    private IDamagable _damagableImplementation;
    public int health
    {
        get => _damagableImplementation.health;
        set => _damagableImplementation.health = value;
    }

    public void TakeExplosionForce(int amount)
    {
        _damagableImplementation.TakeExplosionForce(amount);
    }

    public void Die()
    {
        _damagableImplementation.Die();
    }
}
