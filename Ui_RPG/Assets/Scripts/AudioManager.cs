using UnityEngine;

public class AudioManager : MonoBehaviour
{
   
    [SerializeField] AudioSource SFXSource;

    public AudioClip shield;
    
    public AudioClip hurt;


    public AudioClip gameOver;
    public AudioClip win;
    public AudioClip levelUp;
    public AudioClip selected;

    public AudioClip attack;
    public AudioClip attackPoison;

    void Start()
    {
        
    }

    public void PlaySFX(AudioClip clip)
    {
        SFXSource.PlayOneShot(clip);
    }
}
