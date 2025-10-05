using UnityEngine;

public class TriggerSound : MonoBehaviour
{
    public AudioSource getSound;
    void Start()
    {
        getSound = GetComponent<AudioSource>();
    }
 void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            getSound.Play();
        }
    }

}
