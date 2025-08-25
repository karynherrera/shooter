using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class TargetDamage : MonoBehaviour
{
    public Slider targetLife;
    

    public void triggerDamage(float damage)
    {
        if (targetLife.value <= 0) return;
        StartCoroutine(bajarVida(damage));
    }

    IEnumerator bajarVida(float damage)
    {
       
        float vidaObjetivo = targetLife.value - damage;
        if (vidaObjetivo < 0)
        {
            vidaObjetivo = 0;
        }

        while (targetLife.value > vidaObjetivo)
        {
           
            targetLife.value -= 1f;
            yield return new WaitForSeconds(0.03f);
        }

        targetLife.value = vidaObjetivo;

        if (targetLife.value == 0) {

            Destroy(gameObject);
           
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        
        if (collision.gameObject.CompareTag("bulletGun"))
        {
            triggerDamage(25);
        }
        if (collision.gameObject.CompareTag("bulletShootGun"))
        {
            triggerDamage(50);
        }
    }

}
