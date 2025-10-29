using UnityEngine;

public class Audio3 : MonoBehaviour
{
    public AudioSource audioSource;


    void OnTriggerEnter(Collider other)
    {
        Debug.Log("Triggered by " + other.gameObject.name);


        if (other.CompareTag("Player"))
        {
            Debug.Log("is triggerd");
            audioSource.Play();
        }
    }
}
