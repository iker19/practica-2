
using UnityEngine;
using UnityEngine.SceneManagement;

public class manager2 : MonoBehaviour
{

    public void start()
    {
        GameManager.Instancia.setBarra(null);
        switch (GameManager.Instancia.getStage())
        {
            case 0:
                
                SceneManager.LoadScene("space");
            break;
            case 1:

                SceneManager.LoadScene("platformer");
            break;
        }
        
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
