using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GoalTrigger : MonoBehaviour
{
    public GameObject levelCompleteText;
    public AudioSource musicSource;
    public GameObject Player;

    private bool levelComplete = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !levelComplete)
        {
            //Invoke(nameof(MyDelayFunction), 3.0f);
            levelComplete = true;


            if (levelCompleteText != null)
            {
                levelCompleteText.SetActive(true);
            }

            if (musicSource != null)
            {
                musicSource.Stop();
            }
            //Destroy(Player);
            
                Cursor.lockState = CursorLockMode.None;
                SceneManager.LoadSceneAsync("Husniya");
            

            Debug.Log("LEVEL COMPLETE!");
        }
    }
}