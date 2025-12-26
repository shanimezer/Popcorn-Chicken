using UnityEngine;

public interface IDamagable
{
  public int health { get; set; }
 public bool isKnockedBac { get; set; }
  public void TakeExplosionForce(float freezeTime);
  public void Die();
}
