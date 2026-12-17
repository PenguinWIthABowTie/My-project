using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuSystem : MonoBehaviour
{
    public GameObject book;
    Animator animBook;
    Animator animCam;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animBook = book.GetComponent<Animator>();
        animCam = GetComponent<Animator>();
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
