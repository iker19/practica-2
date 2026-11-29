using System.Threading;
using UnityEngine;

public class enemybase : MonoBehaviour
{
    [SerializeField] private GameObject explosionPrefab;
    [SerializeField] private float speed;
    [SerializeField] private float maxhealth;
    [SerializeField] private float time;
    [SerializeField] private Transform point;
    [SerializeField] private bool inverted = false;
    private float health;
    private bool active;
    private float duration;
    private bool exiting;
    private bool entering;
    private Rigidbody2D body;

    public bool getActive()
    {
        return active;
    }
    public bool getEntering()
    {
        return entering;
    }
    public void setSpeed(float speednew)
    {
        speed = speednew;
    }
    public void setInverted(bool invertednew)
    {
        inverted = invertednew;
    }
    public bool getInverted()
    {
        return inverted;
    }
    public void damaged(float dmgval)
    {
        
        health -= dmgval;
        Debug.Log(dmgval+" "+health+" "+maxhealth);
        GetComponent<AudioSource>().Play();
        if (health <= 0)
        {
            destroy();
        }
    }
    //destroy
    private void destroy()
    {
        active = false;
        Instantiate(explosionPrefab, transform.position, transform.rotation);
        Destroy(gameObject);
    }

    void Start()
    {
        health = maxhealth;
        active = true;
        body = GetComponent<Rigidbody2D>();
        entering = true;
        
    }
    void Update()
    {
        if (active)
        {
            if (entering)
            {
                duration += Time.deltaTime;
                if (!inverted)
                {
                    body.linearVelocityX = -1 * 10;
                }
                else
                {
                    body.linearVelocityX = 1 * 10;
                }
                if (duration >= 0.6f)
                {
                    body.linearVelocityX = 0;
                    entering = false;
                    duration = 0;
                }
                if (!inverted)
                {
                    transform.rotation = new Quaternion(0,0,0,0);
                }
                else
                {
                    transform.rotation = new Quaternion(0,0,180,0);
                }
            }
            else
            {
                if (time !=-1)
                {
                    duration += Time.deltaTime;
                    float step = Time.deltaTime*speed;
                    if (!inverted)
                    {
                        transform.position = Vector3.MoveTowards(transform.position, point.position, step);
                    }
                    else
                    {
                        transform.position = Vector3.MoveTowards(transform.position*-1, point.position, step);
                    }
                    
                    //transform.Translate(new Vector2(1, 0) * Time.deltaTime *speed);
                    if (duration > time)
                    {
                        active = false;
                        duration = 0;
                        time = 2;
                        exiting = true;
                        if (!inverted)
                        {
                            transform.rotation = new Quaternion(0,0,180,0);
                        }
                        else
                        {
                            transform.rotation = new Quaternion(0,0,0,0);
                        }
                        
                    }
                }
                else{}
                
            }

        }
        else if (exiting)
        {
            duration += Time.deltaTime;
            
            if (duration > time)
            {
                Destroy(gameObject);
            }
            else
            {
                body.linearVelocityX = 1 * 10;
            }
        }
    }
    public void setTimer(int newtimer)
    {
        time = newtimer;
    }
}
