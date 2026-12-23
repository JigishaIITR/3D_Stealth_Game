using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class ClapBeacon : MonoBehaviour
{
    [SerializeField] AudioClip clapClip;              
    [SerializeField] float farInterval = 1.2f;        // seconds between claps when far
    [SerializeField] float nearInterval = 0.25f;      // seconds between claps when close
    [SerializeField] float maxDistance = 30f;         // beyond this = too far

    AudioSource src;
    Transform player;
    float timer;

    void Start()
    {
        src = GetComponent<AudioSource>();                                  
        player = FindFirstObjectByType<PlayerController>().transform;
    }

    void Update()
    {
        float dist = Vector3.Distance(player.position, transform.position);               
        float closeness = 1f - Mathf.Clamp01(dist / maxDistance);        
        float interval = Mathf.Lerp(farInterval, nearInterval, closeness);      

        timer += Time.deltaTime;
        if (timer >= interval)
        {
            src.PlayOneShot(clapClip);
            timer = 0f;
        }
    }
}