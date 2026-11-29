using UnityEngine;

public class dialogueTrigger : MonoBehaviour
{
    [SerializeField] private string text;
    [SerializeField] private GameManager manager;
    [SerializeField] private bool transition;
    [SerializeField] private bool stop;
    [SerializeField] private bool reset;

    public void startdialogue()
    {
        manager.playText(text,transition,stop);
        Destroy(gameObject);
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log(collision.gameObject.CompareTag("MainCamera"));
        if (collision.gameObject.CompareTag("MainCamera"))

        {
            if (reset)
            {
                manager.quickreset();
            }
            startdialogue();
            
        }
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
