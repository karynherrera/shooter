using UnityEngine;

public class bullet : MonoBehaviour
{
    public TargetDamage target;
    public int damage;

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("target"))
        {
            Debug.Log("le dio al target");
            if (target != null) {
                target.triggerDamage(damage);
            }
        }
    }
    
}
