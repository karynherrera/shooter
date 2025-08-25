using UnityEngine;

public class weaponSwitch : MonoBehaviour
{

    public GameObject gun;
    public GameObject shotgun;


    public void switchWeapon()
    {
        if (gun != null && gun.activeInHierarchy)
        {
            gun.SetActive(false);
            shotgun.SetActive(true);

        } else if (shotgun != null && shotgun.activeInHierarchy)
        {
            shotgun.SetActive(false);
            gun.SetActive(true);
        }
    }
}
