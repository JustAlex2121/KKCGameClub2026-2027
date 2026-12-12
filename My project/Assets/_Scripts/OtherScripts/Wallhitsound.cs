using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class Wallhitsound : MonoBehaviour
{
   [SerializeField] private AudioClip wallhitclip;
   [SerializeField] private float minImpactForce = 2f;


   private AudioSource audioSource;

   private void Awake()
   {
        audioSource = GetComponent<AudioSource>();
   }

   private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Environment") && collision.relativeVelocity.magnitude >= minImpactForce)
        {
            audioSource.PlayOneShot(wallhitclip);
        }    
    }
}
