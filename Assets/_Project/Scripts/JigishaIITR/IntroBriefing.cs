using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class IntroBriefing : MonoBehaviour
{
    [SerializeField] AudioClip introClip;
    [SerializeField] KeyCode skipKey = KeyCode.Space;

    AudioSource src;
    float timeLeft;
    bool running;

    void Start()
    {
        if (introClip == null) return;
        src = GetComponent<AudioSource>();
        src.PlayOneShot(introClip);
        timeLeft = introClip.length;          
        Time.timeScale = 0f;      
        running = true;
    }

    void Update()
    {
        if (!running) return;
        timeLeft -= Time.unscaledDeltaTime;         
        if (timeLeft <= 0f || Input.GetKeyDown(skipKey)) EndIntro();
    }

    void EndIntro()
    {
        running = false;
        src.Stop();                 // cuts the intro if the player skipped
        Time.timeScale = 1f;     
    }
}
