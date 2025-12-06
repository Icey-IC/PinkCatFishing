using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class StartScene : MonoBehaviour
{
    public Animator transition;
    public GameObject text;
    private AudioSource SEplayer;


    public float transitionTime = 1f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SEplayer = text.GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Space)) 
        {
            StartCoroutine(LoadScene(SceneManager.GetActiveScene().buildIndex + 1));
            SEplayer.Play();
        }

    }

    public void PlayBottonClick()
    {

    }

    public void CloseBottonClick() 
    {
        Application.Quit();
    }

    IEnumerator LoadScene (int sceneIndex)
    {
        transition.SetTrigger("Transition_Start");

        yield return new WaitForSeconds(transitionTime);

        transition.SetTrigger("Transition_Load");

        SceneManager.LoadScene(sceneIndex);
    }
}
