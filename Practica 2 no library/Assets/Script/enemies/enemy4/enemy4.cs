

using UnityEngine;


public class enemy4 : MonoBehaviour
{
    [SerializeField] private Sprite projectileSprites;
    [SerializeField] private bool state;
    [SerializeField] private float speed;

    private bool laseron;
    private float aimto;
    private bool upordown;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        laseron = true;
        upordown = true;
        Laser script1 = transform.GetChild(0).GetComponent<Laser>();
        script1.fire(true,state);
        aimto = -50;
    }

    // Update is called once per frame
    void Update()
    {
        if (GetComponent<enemybase>().getActive()&&!GetComponent<enemybase>().getEntering())
        {
            Laser script1 = transform.GetChild(0).GetComponent<Laser>();
            script1.fire(false,state);
            float valor = speed *Time.deltaTime;
            transform.rotation = Quaternion.Euler(0,180,0);
            transform.GetChild(1).position = new Vector2(transform.position.x+5,transform.position.y);
            //body.linearVelocityX = -1*speed;
            if (aimto<-50)
            {
                upordown = true;
            }
            else if(aimto>50)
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
            
            if (GetComponent<enemybase>().getInverted())
            {
                transform.rotation = Quaternion.Euler(new Vector3(0, 180, aimto*-1));
            }
            else{transform.rotation = Quaternion.Euler(new Vector3(0, 0, aimto));}

        }
        else if (!GetComponent<enemybase>().getEntering()&&laseron)
        {
            laseron = false;
            Laser script1 = transform.GetChild(0).GetComponent<Laser>();
            script1.disable();
        }
        
        
    }
}
