using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


public class boss : MonoBehaviour
{
    [SerializeField] private float hp;
    private float maxhp;
    [SerializeField] private float speed;
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Sprite[] attacksprite1;
    [SerializeField] private GameObject vida;
    [SerializeField] private Transform[] markers;
    [SerializeField] private Transform shotpoint;
    [SerializeField] private bool actiu = true;
    [SerializeField] private int movementmode = 0;
    [SerializeField] private int vehabiormode = 0;
    int vehabiormodelast = 0;
    [SerializeField] private int timerinbetween = 0;
    [SerializeField] private laserboss laser;
    [SerializeField] private Sprite[] sprites;
    [SerializeField] private GameObject transition;
    [SerializeField] private GameObject explosion;
    [SerializeField] private GameObject explosionlist;
    //timer between modes, timer in between movement, shoot time head, explosions at the end
    private float[] timers = { 0, 0, 0, 0 };
    private int[] randomformovement = { 0, 0, 0 };
    private int attackvariationhead = 0;
    private int explosioncount = 0;
    private bool fightended = false;
    private GameObject player;
    private float aimto;
    private bool upordown = true;
    public bool getActive()
    {
        return actiu;
    }
    public void damage(float value)
    {
        if (actiu)
        {
            hp -= value;
            vida.GetComponent<Image>().fillAmount = hp / maxhp;
            if (hp < 1)
            {
                fightended = true;
                Destroy(GetComponent<Collider2D>());

                Destroy(transform.GetChild(2).gameObject);
                
                actiu = false;
                movementmode = 0;
                vehabiormode = 0;
            }
        }
        
    }
    public void startFight()
    {
        transform.GetChild(3).GetComponent<Animator>().SetBool("state",false);
        GetComponent<SpriteRenderer>().sprite = sprites[1];
        GetComponent<Animator>().SetBool("started", false);
        GetComponent<Animator>().enabled = false;
        movementmode = 0;
        vehabiormode = 1;
        actiu = true;
        maxhp = hp;
        player = GameObject.FindGameObjectsWithTag("Player")[0];
    }
    public void lookatplayer()
    {
        Vector3 targetPos = player.transform.position;
        Vector3 thisPos = transform.position;
        targetPos.x = targetPos.x - thisPos.x;
        targetPos.y = targetPos.y - thisPos.y;
        float angle = Mathf.Atan2(targetPos.y, targetPos.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(new Vector3(0, 0, angle));
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        maxhp = hp;
    }
      private void shothead()
    {
        GetComponent<AudioSource>().Play();
        bool modeattack = true;
        Sprite spriteattack = null;
        int shootmode = 0;
        if (hp<maxhp/2)
        {
            if (attackvariationhead > 1)
            {
                attackvariationhead = 0;
            }
        }
        else
        {
            if (attackvariationhead > 3)
            {
                attackvariationhead = 0;
            }
        }
        if (hp<maxhp/2)
        {
            if (attackvariationhead == 1)
            {
                modeattack = false;
                spriteattack = attacksprite1[1];
            }
            else
            {
                modeattack = true;
                spriteattack = attacksprite1[0];
            } 
        }
        else
        {
           if (attackvariationhead > 1)
            {
                modeattack = false;
                spriteattack = attacksprite1[1];
            }
            else
            {
                modeattack = true;
                spriteattack = attacksprite1[0];
            } 
        }
        

        attackvariationhead++;
        List<Projectile> llista = new List<Projectile>();

        Vector3 targetPos = player.transform.position;
        Vector3 thisPos = transform.position;
        targetPos.x = targetPos.x - thisPos.x;
        targetPos.y = targetPos.y - thisPos.y;
        float angle = Mathf.Atan2(targetPos.y, targetPos.x) * Mathf.Rad2Deg;
        for (int i = 0; i < 7; i++)
        {

            switch (i)
            {
                case 0:
                    shotpoint.transform.rotation = Quaternion.Euler(new Vector3(0, 0, angle-90));
                    break;
                case 1:
                    shotpoint.transform.rotation = Quaternion.Euler(new Vector3(0, 0, angle-80));
                    break;
                case 2:
                    shotpoint.transform.rotation = Quaternion.Euler(new Vector3(0, 0, angle-70));
                    break;
                case 3:
                    shotpoint.transform.rotation = Quaternion.Euler(new Vector3(0, 0, angle-60));
                    break;
                case 4:
                    shotpoint.transform.rotation = Quaternion.Euler(new Vector3(0, 0, angle-100));
                    break;
                case 5:
                    shotpoint.transform.rotation = Quaternion.Euler(new Vector3(0, 0, angle-110));
                    break;
                case 6:
                    shotpoint.transform.rotation = Quaternion.Euler(new Vector3(0, 0, angle-120));
                    break;
            }
            GameObject proyectil = Instantiate(projectilePrefab, shotpoint.position, shotpoint.rotation);
            Projectile script = proyectil.GetComponent<Projectile>();
            script.fire(0, 8, shotpoint.up, 3, false, modeattack, spriteattack);
        }


    }
    public void turnonlaser()
    {
        if (!laser.getPlayer())
        {

            laser.fire(true,true);
            laser.GetComponent<Animator>().SetBool("on",false);
            laser.transform.GetChild(0).GetComponent<SpriteRenderer>().color = new Color(1f,1f,1f,0f);
            laser.transform.GetChild(1).GetComponent<SpriteRenderer>().color = new Color(1f,1f,1f,0f);
            laser.transform.GetChild(3).GetComponent<SpriteRenderer>().color = new Color(1f,1f,1f,0f);
        }
        else
        {

            laser.transform.GetChild(0).GetComponent<SpriteRenderer>().color = new Color(1f,1f,1f,1f);
            laser.transform.GetChild(1).GetComponent<SpriteRenderer>().color = new Color(1f,1f,1f,1f);
            laser.transform.GetChild(3).GetComponent<SpriteRenderer>().color = new Color(1f,1f,1f,1f);
            laser.GetComponent<Animator>().SetBool("on",true);
            laser.fire(false,true);
        }
        
    }
    private void movementHead()
    {
        float step = speed * Time.deltaTime;

        Vector2 target = new Vector2();

        switch (movementmode)
        {
            // not moving, from right to left, top and down
            case 0:
                break;

            case 1:
                //right top
                target = new Vector2(markers[0].position.x, markers[0].position.y);
                transform.position = Vector3.MoveTowards(transform.position, target, step);
                lookatplayer();
                break;
            case 2:
                //right top
                target = new Vector2(markers[1].position.x, markers[1].position.y);
                transform.position = Vector3.MoveTowards(transform.position, target, step);
                lookatplayer();
                break;
            case 3:
                //right top
                target = new Vector2(markers[2].position.x, markers[2].position.y);
                transform.position = Vector3.MoveTowards(transform.position, target, step);
                transform.rotation = Quaternion.Euler(new Vector3(0, 0, 270));
                transform.GetChild(4).GetComponent<Animator>().SetBool("on",false);
                break;
            case 4:
                //right top
                target = new Vector2(markers[3].position.x, markers[3].position.y);
                transform.position = Vector3.MoveTowards(transform.position, target, step);
                transform.rotation = Quaternion.Euler(new Vector3(0, 0, 270));
                transform.GetChild(4).GetComponent<Animator>().SetBool("on",true);
                break;
            case 5:
                //right top
                target = new Vector2(markers[2].position.x, markers[2].position.y);
                transform.position = Vector3.MoveTowards(transform.position, target, step);
                float valor = 30 *Time.deltaTime;
                if (aimto<-70)
                {
                    upordown = true;
                }
                else if(aimto>70)
                {
                    upordown = false;
                }
                if (upordown)
                {
                    aimto+=valor;
                }
                else
                {
                    aimto-=valor;
                }
                transform.rotation = Quaternion.Euler(new Vector3(0, 0, 270+aimto));
                break;

        }

    }
    private void behabior()
    {
        if (vehabiormode != vehabiormodelast)
        {
            vehabiormodelast = vehabiormode;
            timers[1] = 0;

            randomformovement[0] = Random.Range(0, 2);
            randomformovement[1] = Random.Range(0, 2);
            if (hp < maxhp / 2)
            {
                randomformovement[2] = Random.Range(2, 3);

            }
            else
            {
                randomformovement[2] = Random.Range(3, 5);
            }

        }
        switch (vehabiormode)
        {
            // not moving
            case 0:
                break;

            case 1:
                //default left,shoot, right,shoot, middle,lazer

                if (timers[1] < timerinbetween)
                {
                    movementmode = 1;
                    movementHead();
                }
                else if (timers[1] < (timerinbetween * 2))
                {
                    Debug.Log(1);
                    timers[2] += Time.deltaTime;
                    if (timers[2] > 0.5)
                    {
                        timers[2] = 0;
                        movementHead();
                        shothead();

                    }
                }
                else if (timers[1] < (timerinbetween * 3))
                {
                    movementmode = 2;
                    movementHead();
                }else if (timers[1] < (timerinbetween * 4))
                {
                    Debug.Log(2);
                    timers[2] += Time.deltaTime;
                    if (timers[2] > 0.5)
                    {
                        timers[2] = 0;
                        movementHead();
                        shothead();

                    }
                }
                else if (timers[1] < (timerinbetween * 5))
                {
                    movementmode = 3;
                    movementHead();

                }
                else if (timers[1] < (timerinbetween * 8))
                {
                    movementmode = 5;
                    movementHead();
                    if (timers[3] == 0)
                    {
                        timers[3] =1;
                        laser.transform.GetChild(2).GetComponent<Animator>().SetBool("on",true);
                    }
                    
                }
                else if (timers[1] < (timerinbetween * 8.5))
                {
                    movementmode = 3;
                    if (timers[3] == 1)
                    {
                        timers[3] =2;
                        turnonlaser();
                    }
                    
                    
                    
                }
                else
                {
                    movementmode = 0;
                    timers[1] = 0;
                    timers[3] =0;
                    vehabiormode = 2;
                }
                break;
            case 2:
                //default left,shoot, right,shoot, middle,lazer

                if (timers[1] < (timerinbetween * 1))
                {
                    movementmode = 4;
                    transform.GetChild(3).GetComponent<Animator>().SetBool("state",true);
                    GetComponent<SpriteRenderer>().sprite = sprites[0];
                    this.tag = "boss-white";
                    movementHead();
                }
                else if (timers[1] < (timerinbetween * 2))
                {
                    movementmode = 3;
                    transform.GetChild(3).GetComponent<Animator>().SetBool("state",false);
                    GetComponent<SpriteRenderer>().sprite = sprites[1];
                    this.tag = "boss-black";
                    movementHead();
                }
                else
                {
                    movementmode = 0;
                    timers[1] = 0;
                    vehabiormode = 1;
                }
                break;

        }

    }
    // Update is called once per frame
  
    void Update()
    {
        
        if (actiu)
        {
            //segment movement


            //movementHead();
            
            timers[1] += Time.deltaTime;
            behabior();

            
        }

        if (fightended)
        {
            timers[3] += Time.deltaTime;
            if (timers[3] > 0.1)
            {
                
                Debug.Log(explosioncount+" "+explosionlist.transform.childCount);
                if (explosionlist.transform.childCount > explosioncount)
                {
                    explosionlist.transform.GetChild(explosioncount).GetComponent<SpriteRenderer>().color = new Color(1,1,1,1);
                    explosionlist.transform.GetChild(explosioncount).GetComponent<AudioSource>().enabled =true;
                    explosionlist.transform.GetChild(explosioncount).GetComponent<Animator>().enabled =true;
                    timers[3] = 0;
                }else 
                {
                        
                        Destroy(transform.GetComponent<SpriteRenderer>());
                        if (timers[3] > 0.8)
                            {
                                transitionstart();
                            }
                            if (timers[3] > 1.8)
                            {
                                leveltransition();
                            }
                    
                    
                }

            }
        }

    }
    public void leveltransition()
    {
        SceneManager.LoadScene("transition3");
    }
    public void transitionstart()
    {
        transition.GetComponent<Animator>().SetBool("on",true);
    }
}

