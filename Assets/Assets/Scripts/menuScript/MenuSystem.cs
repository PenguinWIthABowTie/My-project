using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class MenuSystem : MonoBehaviour
{
    public GameObject book;
    Animator animBook;
    Animator animCam;
    AudioSource audioSource;
    AudioClip menuMusic;
    public float fadeDuration;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animBook = book.GetComponent<Animator>();
        animCam = GetComponent<Animator>();

        audioSource = GetComponent<AudioSource>();
    }



    public void StartNewGame()
    {
        SceneManager.LoadSceneAsync(1);
    }

    public void StartLoadGame()
    {
        SceneManager.LoadSceneAsync(1);
    }

    public void StartExitGame()
    {
        Application.Quit();
    }

    public void MusicOn()
    {
        audioSource.volume = 0f;
        audioSource.Play();

        StartCoroutine(FadeIn());
    }

    IEnumerator FadeIn()
    {
        float elapsedTime = 0f;

        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;

            audioSource.volume = Mathf.Lerp(0f, 1f, elapsedTime / fadeDuration);

            yield return null;
        }

        audioSource.volume = 0.3f;
    }

    public void NewGame()
    {
        animBook.SetTrigger("CloseBook");
        animCam.SetTrigger("NewGame");
    }

    public void LoadGame()
    {
        animBook.SetTrigger("CloseBook");
        animCam.SetTrigger("LoadGame");

    }

    public void ExitGame()
    {
        animBook.SetTrigger("CloseBook");
        animCam.SetTrigger("ExitGame");

    }

    public void BookOpened()
    {
        animBook.SetTrigger("OpenBook");
    }

}
