using UnityEngine;
using TMPro;

public class Collision : MonoBehaviour
{

    [SerializeField] AudioClip pickupSFX;
    [SerializeField] [Range(0,1)] float pickupVolume = 0.5f;
    [SerializeField] AudioClip deliverySFX;
    [SerializeField] [Range(0,1)] float deliveryVolume = 0.5f;
    [SerializeField] int score = 0;
    [SerializeField] TMP_Text score_text;

    bool hasPackage = false;

    [SerializeField] float destroyDelay = 0.5f;


    void UpdateScoreText()
    {
    score_text.text = "Score: " + score;
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Pickup") && hasPackage == false)
        {
            Debug.Log("Package Collected");
            AudioSource.PlayClipAtPoint(pickupSFX, Camera.main.transform.position, pickupVolume);
            hasPackage = true;  
            GetComponent<ParticleSystem>().Play();
            Destroy(collision.gameObject, destroyDelay);            
        }

        if (collision.CompareTag("Customer") && hasPackage)
        {
            Debug.Log("Package Delivered");
            AudioSource.PlayClipAtPoint(deliverySFX, Camera.main.transform.position, deliveryVolume);
            hasPackage = false;
            GetComponent<ParticleSystem>().Stop();    
            score ++;
            UpdateScoreText();
        }
        
    }

void Start()
    {
        UpdateScoreText();
    }

}


