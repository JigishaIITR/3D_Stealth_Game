using UnityEngine;
[RequireComponent(typeof(AudioSource))]
public class BeepTimer : MonoBehaviour
{
    [SerializeField] private float interval = 1f;
    [SerializeField] private float timer = 0f;

    [SerializeField] private float minPitch = 0.95f;
    [SerializeField] private float maxPitch = 1.05f;

    private AudioSource audioSource;     //audiosource on this object

    void Awake()                        
    {
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        timer = timer + Time.deltaTime;
        if(timer>=interval)
        {
            audioSource.pitch = Random.Range(minPitch, maxPitch) ;
            audioSource.PlayOneShot(audioSource.clip); 
            timer -= interval;
        }
    }
}
