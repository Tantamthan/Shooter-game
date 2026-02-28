using UnityEngine;
using UnityEngine.EventSystems; 


[RequireComponent(typeof(AudioSource))]
public class UIClickSound : MonoBehaviour, IPointerClickHandler 
{
    public AudioClip clickSound; // Kéo file âm thanh 
    private AudioSource audioSource;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

  //hàm tự động gọi khi ấn nút chuột
    public void OnPointerClick(PointerEventData eventData)
    {
        if (clickSound != null)
        {
            audioSource.PlayOneShot(clickSound);
        }
    }
}