using UnityEngine;

public interface IDamagable
{
  public int health { get; set; }
  public void TakeExplosionForce(int amount);
  public void Die();
}
