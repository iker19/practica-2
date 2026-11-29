using System.Diagnostics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class manager3 : MonoBehaviour
{


    public void start()
    {
        SceneManager.LoadScene("transition1");
    }
    public void exit()
    {
        Application.Quit();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
