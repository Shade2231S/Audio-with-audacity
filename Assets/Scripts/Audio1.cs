using UnityEngine;
using UnityEngine.Audio;

public class Audio :MonoBehaviour
{
    public AudioSource audioSource;


    void OnTriggerEnter(Collider other)
    {
        Debug.Log("Triggered by " +other.gameObject.name);


        if (other.CompareTag("Player"))
        {
            Debug.Log("is triggerd");
            audioSource.Play();
        }
    }


}
