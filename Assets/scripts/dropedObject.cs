using UnityEngine;

public class dropedObject : MonoBehaviour
{
    public AudioSource itemIsDropped;
    void Start()
    {
        itemIsDropped = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    


    public void OnCollisionEnter(Collision collision)
    {
        if (collision.transform.CompareTag("Floor"))
        {
            if (itemIsDropped != null && itemIsDropped.clip != null)
            {
                itemIsDropped.Play();
            }
        }
    }
}
