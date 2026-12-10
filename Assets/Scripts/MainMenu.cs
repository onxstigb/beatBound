using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void PlayGame()
    {
        SceneManager.LoadSceneAsync("Main Area");
    }

    public void QuitGame()
    {
        Application.Quit();
    }
    public void Update()
    {
        if (Keyboard.current.yKey.isPressed)
        {
            Cursor.lockState = CursorLockMode.None;
            SceneManager.LoadSceneAsync("Husniya");
        }
    }
}
