using UnityEngine;
using UnityEngine.SceneManagement;

public class ChangeScene : MonoBehaviour
{
    public void GoToTitleScene()
    {
         SceneManager.LoadScene("Title Screen");
    }

    public void GoToStatrtingScene()
    {
         SceneManager.LoadScene("Starting Scene"); 
    }

    public void GoToFloor1()
    {
         SceneManager.LoadScene("Floor 1");

    }

    public void GoToFloor2()
    {
        SceneManager.LoadScene("Floor 2");

    }
}
