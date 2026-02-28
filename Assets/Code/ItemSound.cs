using UnityEngine;

public class ItemSound : MonoBehaviour
{
    public AudioClip pickupSound; 

    private void OnTriggerEnter2D(Collider2D collision)
    {
        
        if (collision.CompareTag("Player"))
        {
            if (SoundManager.Instance != null && pickupSound != null)
            {
               
                SoundManager.Instance.PlayRandomPitch(pickupSound, 0.7f);
            }
        }
    }
}