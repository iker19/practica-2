
using UnityEngine;
using UnityEngine.SceneManagement;


public class PlayerController : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Transform[] projectilespawn;
    [SerializeField] private Sprite[] projectilsprite;
    [SerializeField] private GameManager manager;
    [SerializeField] private GameObject explosionprefab;

    //true = white black = false
    private bool state;
    private Inputs inputController;
    private Animator animations;
    private float changing;
    private float inmunityFrames;
    private bool hit;
    private float time;

    private void Disparar()
    {
        GetComponent<AudioSource>().Play();
        for (int i = 0; i < projectilespawn.Length; i++)
        {

            float distancia = 1;
            GameObject proyectil = Instantiate(projectilePrefab, projectilespawn[i].position, projectilespawn[i].rotation);
            Projectile script = proyectil.GetComponent<Projectile>();
 
            int proyectile = 0;
            if (!state)
            {
                proyectile =1;
            }
            script.fire(manager.getDmg(),20,projectilespawn[i].up,distancia,true,state,projectilsprite[proyectile]);
        }
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("enemy-white")||collision.gameObject.CompareTag("enemy-black"))
        {
            damage();
        }
        if (collision.gameObject.CompareTag("obstacle-white")||collision.gameObject.CompareTag("obstacle-black"))
        {
            damage();
        }
        if (collision.gameObject.CompareTag("healing"))
        {
            manager.setHealth(1);
            Destroy(collision.gameObject);
        }

    }
    private void change()
    {

        if (changing<0)
        {
            changing = 0.5f;
            if (state!=animations.GetBool("state"))
            {
                animations.SetBool("state",state);
            }
            
            if (state)
            {
                animations.SetBool("state",false);
                //state=false;
            }else{
                animations.SetBool("state",true);
                //state=true;
            }
        }
        
    }
    public void towite()
    {
        state = true;
    }
    public void toblack()
    {
        state = false; 
    }
    public void damage()
    {
        if (!hit)
        {
            animations.SetBool("damaged",true);
            hit = true;
            manager.setHealth(-1);
        }
        if (manager.getVida() <=0)
        {
            Instantiate(explosionprefab, transform.position, transform.rotation);
            manager.lose();
        }
        
    }
    //perde partida
    public bool getState()
    {
        return state;
    }
    public GameManager getManager()
    {
        return manager;
    }
    void Start()
    {
        animations = GetComponent<Animator>();
        state = true;
        changing = 0.7f;
        enable(true);
    }
    private void Awake()
    {
        inputController = new Inputs();

    }

    // Update is called once per frame
    void Update()
    {
        if (manager.getVida()>0)
        {
            changing -= Time.deltaTime;
            movePlayer();
            if (inputController.Player.Shooting.WasPressedThisFrame()) 
            {
                Disparar();
            }
            
            if (inputController.Player.Change.WasPressedThisFrame() &&!hit) 
            {
                change();
            }
            if (hit)
            {
                inmunityFrames +=Time.deltaTime;
                if (inmunityFrames >0.8f)
                {
                    inmunityFrames = 0;
                    animations.SetBool("damaged",false);
                    hit = false;
                }
            }
        }
        else
        {
            time+=Time.deltaTime;
            if (time>1)
            {
                SceneManager.LoadScene("death");
                Destroy(gameObject);
            }
            

            
        }
        
    }
    public void enable(bool status)
    {
        if (status)
        {
            inputController.Player.Enable();
        }
        else
        {
            inputController.Player.Disable();
        }
    }
    //moviment del jugador
    public void movePlayer()
    {
        Vector2 direccion = inputController.Player.Movement.ReadValue<Vector2>();
        Vector2 movimiento = direccion * speed * Time.deltaTime;
        transform.Translate(movimiento);
    }
}
