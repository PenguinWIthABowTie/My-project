using UnityEngine;

public class BookController : MonoBehaviour
{
    AudioSource audioSource;
    public AudioClip openSound;
    public AudioClip closeSound;
    public AudioClip pageFlip1;
    public AudioClip pageFlip2;
    public AudioClip pageFlip3;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void BookOpen()
    {
        audioSource.PlayOneShot(openSound);
    }

    public void BookClose()
    {
        audioSource.PlayOneShot(closeSound);
    }

    public void PageFlip1()
    {
        audioSource.PlayOneShot(pageFlip1);
    }

    public void PageFlip2()
    {
        audioSource.PlayOneShot(pageFlip2);
    }

    public void PageFlip3()
    {

        audioSource.PlayOneShot(pageFlip3);

    }
}


