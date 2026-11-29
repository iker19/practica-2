
using UnityEngine;
using UnityEngine.Rendering;

public class laserboss : MonoBehaviour
{


    [SerializeField] private bool player = true;
    private Vector3 rotation;
    private Rigidbody2D body;
    private float duration;
    private bool type;

    

        
    public bool getPlayer()
    {
        return player;
    }
    //fire
    public void fire(bool friendly, bool typeval)
    {

        player = friendly;
        //true = white black = false
        type = typeval;

        

    }
    
    public void disable()
    {
        Destroy(gameObject);
    }
    //check collision
    void OnTriggerEnter2D(Collider2D collision)
    {
        //true = white black = false
        //jugador contr enemic
        //enemic contr jugador
        if (collision.gameObject.CompareTag("Player")&&!player)
        {
            if (collision.GetComponent<PlayerController>()!=null)
            {
                    collision.GetComponent<PlayerController>().damage();
            }
            else
            {
                    collision.GetComponent<PlayerControllerAlt>().damage();

            }
            
        }
        
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        body = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
    }
}
