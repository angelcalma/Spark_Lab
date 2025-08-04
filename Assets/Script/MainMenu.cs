using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class MainMenu : MonoBehaviour
{


    public void Main_Menu()
    {
        SceneManager.LoadScene(0);

    }

    public void Library()
    {
        SceneManager.LoadScene(1);

    }



    public void PlayLevel1()
    {
        SceneManager.LoadScene("1L1GANGSW");

    }
    public void PlayLevel2()
    {
        SceneManager.LoadScene("2L2GANGSW");

    }
    public void PlayLevel3()
    {
        SceneManager.LoadScene("3L3GANGSW");

    }




    public void PlayFloorPlanLevels1()
    {
        SceneManager.LoadScene("FloorPlan");

    }


    public void RestartLevel()
    {
        Scene currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentScene.name);
    }


}


