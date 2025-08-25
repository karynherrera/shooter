using UnityEngine;

public class Shoot : MonoBehaviour
{
    public Transform cañon;
    public GameObject bullet;

    public float bulletForce = 1500f;
    public float bulletRate = 0.5f;
   
    

    void Update()
    {
        if (Input.GetButtonDown("Fire1"))
        {
            GameObject newBullet;

            newBullet = Instantiate(bullet, cañon.position, cañon.rotation);
            newBullet.GetComponent<Rigidbody>().AddForce(cañon.forward * bulletForce);
            Destroy(newBullet, 3f);
        }

    }

}
