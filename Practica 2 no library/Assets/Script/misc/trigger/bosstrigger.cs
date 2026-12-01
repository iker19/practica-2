using UnityEngine;

public class bosstrigger : MonoBehaviour
{
    [SerializeField] private string text;
    [SerializeField] private GameObject warning;
    [SerializeField] private DialogueManager dialogue;
    [SerializeField] private bool stopcamera = true;
    [SerializeField] private GameManager manager;
    [SerializeField] private CameraManager camara = null;
    private bool waitingText = false;
    private float time = 0;

    void OnTriggerEnter2D(Collider2D collision)
    {
        
        if (collision.gameObject.CompareTag("MainCamera"))

        {   Destroy(GetComponent<SpriteRenderer>());
            if (camara!=null)
            {
                camara.setzoom(true);
            }
            manager.playText(text,false,stopcamera);
            waitingText = true;
            
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

        if (waitingText)
        {
            
            time+=Time.deltaTime;
            if (time>1f)
            {
                if (!dialogue.getStatus())
                {
                    warning.GetComponent<Animator>().SetBool("start",true);
                    Destroy(gameObject);
                }
            }
            
        }
    }
}
