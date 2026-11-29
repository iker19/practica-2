using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;
using System.Threading.Tasks;
using UnityEngine.UI;
public class DialogueManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI dialoguebox;
    public float letterDelay = 0.05f;
    private Coroutine typingCoroutine;
    private InputAction continuar; 
    private bool actiu =false;

    private void Awake()
        {
            actiu = false;
            continuar = new InputAction(type: InputActionType.Button, binding: "<Keyboard>/anyKey");
            continuar.AddBinding("<Mouse>/leftButton");
            continuar.AddBinding("<Mouse>/rightButton");
            continuar.AddBinding("<Gamepad>/*button");
            continuar.Enable();
        }

    private void OnDestroy()
        {
            continuar?.Disable();
            continuar?.Dispose();
        }

    public async Task StartDialogue(string dialogue)
        {
            
            if (!actiu)
            {
                dialoguebox.text = "";
                if (dialoguebox.transform.parent.GetComponent<Animator>()!=null)
                {
                    dialoguebox.transform.parent.GetComponent<Animator>().SetBool("enter", true);
                }
                
                typingCoroutine = StartCoroutine(escribir(dialogue));
                
            }

            
        }
    public IEnumerator escribir(string dialogue)
        {
            Debug.Log("escribin");
            actiu = true;
            yield return new WaitForSeconds(1);

            dialoguebox.text = "<alpha=000>"+dialogue;
            
            for (int i = 1; i<=dialogue.Length; i++){
                
                dialoguebox.text = dialoguebox.text.Replace("<alpha=000>","");
                dialoguebox.text = dialoguebox.text.Insert(i,"<alpha=000>");
                
                yield return new WaitForSeconds(letterDelay);
            }
            yield return new WaitUntil(() => continuar.triggered);
            if (dialoguebox.transform.parent.GetComponent<Animator>()!=null)
                {
                    dialoguebox.transform.parent.GetComponent<Animator>().SetBool("enter", false);
                }
            
            yield return new WaitForSeconds(2);
            actiu = false;
        }
    
    public void SkipDialogue()
        {
            if (typingCoroutine != null)
            {
                StopCoroutine(typingCoroutine);
                typingCoroutine = null;
            }
        }
    public bool getStatus()
    {
        return actiu;
    }
    void Start()
    {
        actiu =false;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
