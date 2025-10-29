using UnityEngine;

public class ExitAudio1 : MonoBehaviour
{

    public AudioSource audioSource;

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player")) 
        {

                audioSource.Stop(); 
        }
    }

}
