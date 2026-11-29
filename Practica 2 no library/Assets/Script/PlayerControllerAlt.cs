using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerControllerAlt : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private float jumppower;
    [SerializeField] private float jumpduration;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Transform[] projectilespawn;
    [SerializeField] private Sprite[] projectilsprite;
    [SerializeField] private GameObject explosionprefab;
    [SerializeField] private SpriteRenderer transition;

    //true = white black = false
    private bool state;
    private Inputs inputController;
    private Animator animations;
    private float changing;
    private float inmunityFrames;
    private bool hit;
    private float time;
    private bool saltan = false;
    private bool saltarpressed= false;
    private float airtime;
    private float velocity;
    private float direccion = 1;
    private float escalaoriginal;
    private Rigidbody2D rb;
    private float pulsing = 0;
                

    private void Disparar()
    {
        int proyectile = 0;
        if (!state)
        {
            proyectile =1;
        }
        GetComponent<AudioSource>().Play();
        float distancia = 1;
        if (inputController.Player.lookup.IsPressed())
        {
            GameObject proyectil = Instantiate(projectilePrefab, projectilespawn[4].position, projectilespawn[4].rotation);
            Projectile script = proyectil.GetComponent<Projectile>();
            script.fire(GameManager.Instancia.getDmg(),20,projectilespawn[4].up,distancia,true,state,projectilsprite[proyectile]);
            GameObject proyectil2 = Instantiate(projectilePrefab, projectilespawn[5].position, projectilespawn[5].rotation);
            Projectile script2 = proyectil2.GetComponent<Projectile>();
            script2.fire(GameManager.Instancia.getDmg(),20,projectilespawn[5].up,distancia,true,state,projectilsprite[proyectile]);
        }
        else
        {
            GameObject proyectil = Instantiate(projectilePrefab, projectilespawn[0].position, projectilespawn[0].rotation);
            Projectile script = proyectil.GetComponent<Projectile>();
            script.fire(GameManager.Instancia.getDmg(),20,projectilespawn[0].up,distancia,true,state,projectilsprite[proyectile]);
            GameObject proyectil2 = Instantiate(projectilePrefab, projectilespawn[1].position, projectilespawn[1].rotation);
            Projectile script2 = proyectil2.GetComponent<Projectile>();
            script2.fire(GameManager.Instancia.getDmg(),20,projectilespawn[1].up,distancia,true,state,projectilsprite[proyectile]);
        }
        
        
        

        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("enemy-white")||collision.gameObject.CompareTag("enemy-black"))
        {
            damage();
        }
        if ((collision.gameObject.CompareTag("obstacle-white")&&!state)||(collision.gameObject.CompareTag("obstacle-black")&&state))
        {
            damage();
        }
        if (collision.gameObject.CompareTag("healing"))
        {
            GameManager.Instancia.setHealth(1);
            Destroy(collision.gameObject);
        }

    }
    private void change()
    {
        
        if (state)
        {
            animations.SetBool("mode",false);
            state=false;
            transition.GetComponent<Animator>().SetBool("state",state);
        }else{
            animations.SetBool("mode",true);
            state=true;
            transition.GetComponent<Animator>().SetBool("state",state);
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
            hit = true;
            GameManager.Instancia.setHealth(-1);
        }
        if (GameManager.Instancia.getVida() <=0)
        {
            Instantiate(explosionprefab, transform.position, transform.rotation);
            GameManager.Instancia.lose();
        }
        
    }
    //perde partida
    public bool getState()
    {
        return state;
    }
    public GameManager getManager()
    {
        return GameManager.Instancia;
    }
    void Start()
    {
        animations = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        state = true;
        changing = 0.7f;
        escalaoriginal = transform.localScale.x;
        enable(true);
    }
    private void Awake()
    {
        inputController = new Inputs();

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
        //Vector2 direccion = inputController.Player.Movement.ReadValue<Vector2>();
        //Vector2 movimiento = direccion * speed * Time.deltaTime;
        //transform.Translate(movimiento);
        

        if (inputController.Player.Movement.ReadValue<Vector2>().x != 0 &&grounded())
        {
            animations.SetBool("walking",true);
        }
        else
        {
            animations.SetBool("walking",false);
        }
        
        if (inputController.Player.lookup.IsPressed())
        {
            animations.SetBool("lookingup",true);
        }
        else
        {
            animations.SetBool("lookingup",false);
        }

        
        float moviment = inputController.Player.Movement.ReadValue<Vector2>().x;
        float speedactual = speed;
        velocity = speedactual*moviment;
        if (velocity * direccion < 0f)
        {
            direccion *= -1;
            Vector3 scale = transform.localScale;
            scale.x = escalaoriginal * direccion;
            transform.localScale = scale;
        }
        rb.linearVelocity = new Vector2((moviment * velocity)*direccion, rb.linearVelocity.y);

    }
    public void jump()
    {
        // Continuar el salto mientras se mantenga presionada la acción Saltar
        if (inputController.Player.jump.WasPressedThisFrame() && grounded())
        {
            saltan = true;
            saltarpressed = true;
            airtime = 0;
            float poweractual = jumppower;

            rb.linearVelocity = new Vector2(rb.linearVelocity.x, poweractual);
        }
        if (inputController.Player.jump.WasReleasedThisFrame())
        {
            
            saltarpressed = false;

            
        }
        if (inputController.Player.jump.IsPressed() && saltan && saltarpressed)
        {
            if (airtime < jumpduration)
            {
                airtime += Time.deltaTime;
 
                // Aumentar la fuerza de salto continuo si se presiona la acción Boost
                float fuerzaSaltoActual = jumppower;
 
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, fuerzaSaltoActual);
            }
            else
            {
                saltarpressed = false; // El personaje ya no seguirá saltando aunque se mantenga la acción
            }
        }
        // Finalizar el salto cuando se suelta la acción Saltar
        

    }
    void Update()
    {
        if (GameManager.Instancia.getVida()>0)
        {
            changing -= Time.deltaTime;
            movePlayer();
            if (inputController.Player.Shooting.WasPressedThisFrame()) 
            {
                Disparar();
            }
            jump();
            if (inputController.Player.Change.WasPressedThisFrame() &&!hit) 
            {
                change();
            }
            if (hit)
            {
                inmunityFrames +=Time.deltaTime;
                SpriteRenderer coloractual = GetComponent<SpriteRenderer>();
                
                pulsing +=Time.deltaTime;
                coloractual.color = new Color (coloractual.color.r,coloractual.color.g,coloractual.color.b,pulsing);
                if (inmunityFrames >1)
                {
                    inmunityFrames = 0;
                    pulsing = 0;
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
    private bool grounded()
    {
        float anchoPersonaje = GetComponent<Collider2D>().bounds.extents.x;
        Vector2 origenCentro = new Vector2(transform.position.x, transform.position.y);
 
        RaycastHit2D hitCentro = Physics2D.Raycast(origenCentro, Vector2.down, 1.8f, groundLayer);
        Collider2D suelo = Physics2D.OverlapCircle(origenCentro, 0.4f, groundLayer);
 
        return hitCentro.collider != null || suelo != null;

    }
 

}
