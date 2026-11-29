
using UnityEngine;

public class Laser : MonoBehaviour
{


    private bool player = true;
    private Vector3 rotation;
    private Rigidbody2D body;
    private float duration;
    private bool type;

    

        

    //fire
    public void fire(bool friendly, bool typeval)
    {

        player = friendly;
        //true = white black = false
        type = typeval;
        if (!friendly)
        {
            GetComponent<SpriteRenderer>().color = new Color(1.0f, 1.0f, 1.0f, 1f);
        }
        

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
                if (type!=collision.GetComponent<PlayerController>().getState())
                {
                    
                    collision.GetComponent<PlayerController>().damage();
                }
            }
            else
            {
                if (type!=collision.GetComponent<PlayerControllerAlt>().getState())
                {
                    
                    collision.GetComponent<PlayerControllerAlt>().damage();
                }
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
