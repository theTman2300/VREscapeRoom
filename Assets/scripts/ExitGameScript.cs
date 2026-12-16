using UnityEngine;

public class ExitGameScript : MonoBehaviour
{
    public void ExitGame()
    {
        Debug.Log("Quitting game");
        Application.Quit();
    }
}
