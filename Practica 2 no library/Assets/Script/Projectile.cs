
using UnityEngine;

public class Projectile : MonoBehaviour
{
    private float dmg;
    private int speed;
    private bool player;
    private bool fired;
    private Vector3 rotation;
    private Rigidbody2D body;
    private float duration;
    private float durationmax;
    [SerializeField] private bool type;

    

        

    //fire
    public void fire(float dmgval,int speedval, Vector3 orientationval, float durationval, bool friendly, bool typeval, Sprite imatge)
    {
        dmg = dmgval;
        speed = speedval;
        durationmax= durationval;
        player = friendly;
        fired = true;
        rotation = orientationval;
        duration=0;
        //true = white black = false
        type = typeval;
        gameObject.GetComponent<SpriteRenderer>().sprite= imatge;

    }
    //check collision
    void OnTriggerEnter2D(Collider2D collision)
    {
        //true = white black = false
        //jugador contr enemic
        
        if (collision.gameObject.CompareTag("enemy-white")&&player)
        {
            
            switch (type)
            {
                case true:
                    collision.GetComponent<enemybase>().damaged(dmg*0.5f);
                    break;
                case false:
                    collision.GetComponent<enemybase>().damaged(dmg);
                    break;
            };

        }else if (collision.gameObject.CompareTag("enemy-black")&&player)
        {
            switch (type)
            {
                case true:
                    collision.GetComponent<enemybase>().damaged(dmg);
                    break;
                case false:
                    collision.GetComponent<enemybase>().damaged(dmg*0.5f);
                    break;
            };
        }
        else if (collision.gameObject.CompareTag("boss-white")&&player)
        {
            
            switch (type)
            {
                case true:
                    if (collision.GetComponent<headmanager>()!=null)
                    {
                        collision.GetComponent<headmanager>().damage(dmg*0.5f);
                    }else
                    {
                         collision.GetComponent<boss>().damage(dmg*0.5f);
                    }
                    
                    break;
                case false:
                    if (collision.GetComponent<headmanager>()!=null)
                    {
                        collision.GetComponent<headmanager>().damage(dmg);
                    }else
                    {
                        collision.GetComponent<boss>().damage(dmg);
                    }
                    
                    break;
            };
            Destroy(gameObject);

        }else if (collision.gameObject.CompareTag("boss-black")&&player)
        {
            switch (type)
            {
                case false:
                    if (collision.GetComponent<headmanager>()!=null)
                    {
                        collision.GetComponent<headmanager>().damage(dmg*0.5f);
                    }
                    else
                    {
                        collision.GetComponent<boss>().damage(dmg*0.5f);
                    }
                    
                    break;
                case true:
                    if (collision.GetComponent<headmanager>()!=null)
                    {
                        collision.GetComponent<headmanager>().damage(dmg);
                    }else
                    {
                        collision.GetComponent<boss>().damage(dmg);
                    }
                    break;
            };
            Destroy(gameObject);
        }
        else if (collision.gameObject.CompareTag("bossegment")&&player)
        {
            if (collision.GetComponent<segmentmanager>().getStatus()==type)
            {
                collision.GetComponent<segmentmanager>().damage(dmg*0.5f);
            }
            else
            {
                collision.GetComponent<segmentmanager>().damage(dmg);
            }
            Destroy(gameObject);
        }
        //enemic contr jugador
        else if (collision.gameObject.CompareTag("Player")&&!player)
        {
            if (collision.GetComponent<PlayerController>()!=null)
            {
                Debug.Log(type);
                if (type!=collision.GetComponent<PlayerController>().getState())
                {
                    
                    collision.GetComponent<PlayerController>().damage();
                }
            }
            if (collision.GetComponent<PlayerController>()==null)
            {
                if (type!=collision.GetComponent<PlayerControllerAlt>().getState())
                {
                    
                    collision.GetComponent<PlayerControllerAlt>().damage();
                }
            }
            
        }
        
        if (!player&&collision.gameObject.CompareTag("Player"))
        {
            Destroy(gameObject);
        }
        if((collision.gameObject.CompareTag("enemy-white")||collision.gameObject.CompareTag("enemy-black"))&&player){
            Destroy(gameObject);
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
        if (fired)
        {
            duration+=Time.deltaTime;
            transform.position += rotation * speed * Time.deltaTime;
            if (duration >= durationmax)
            {
                 Destroy(gameObject);
            }
        }
    }
}
