using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class transitionmanager : MonoBehaviour
{
    [SerializeField] private DialogueManager dialogue;
    [SerializeField] private GameObject transition;
    [SerializeField] private int next;
    
    private bool dialoguestarted = false;
    public void nextlevel()
    {
        Debug.Log(dialoguestarted);
        Debug.Log(dialogue.getStatus());
        if (dialoguestarted && !dialogue.getStatus())
        {
            switch (next)
            {
                case 1:
                    SceneManager.LoadScene("space");
                break;
                case 2:
                    SceneManager.LoadScene("platformer");
                break;
                case 3:
                    Application.Quit();
                break;
            }
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        transition.GetComponent<Animator>().SetBool("on",false);
        switch (next)
            {
                case 1:
                    dialogue.StartDialogue("Recientemente, un pirata espacial encontró una poderosa fuente de energía, tu única misión es encontrar-lo y recuperar-la. Pero no estará solo, ten cuidado. \nMientras tengas el mismo modo que sus ataques no te afectaran. \n\n Buena suerte \nClic izquierdo, N: disparar \nClic derecho, M: cambiar de modo \nEspacio: saltar");
                    
                break;
                case 2:
                    dialogue.StartDialogue("El pirata especial ha sido derrotado, pero la fuente de energía sigue dentro de sí. Los restos cayeron en unos asteroides cercanos, rápido! Encuentra-lo antes que alguien más lo haga.\nHay demasiados asteroides alrededor, tendrás que activar el modo terrestre para llegar más rápido.\nBuena suerte");
                break;
                case 3:
                    dialogue.StartDialogue("Con la fuente de energí recuperada tu mission a sido completada. \nFelicidades por la vitoria, haora descansa");
                break;
            }
        
        dialoguestarted = true;
    }
    
    // Update is called once per frame
    void Update()
    {
        
    }
}
