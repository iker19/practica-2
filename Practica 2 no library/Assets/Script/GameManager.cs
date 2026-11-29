

using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instancia { get; private set; }
    //valors del jugador
    [SerializeField] int vida;
    [SerializeField] float dmg;
    [SerializeField] int lvl;
    [SerializeField] private GameObject[] barra;
    [SerializeField] private GameObject transition;
    [SerializeField] private DialogueManager dialogue;
    [SerializeField] private PlayerController player;
    [SerializeField] private PlayerControllerAlt playeralt;
    [SerializeField] private CameraManager camara;
    [SerializeField] private int currentscreen = 0;
    private bool camerastop;
    private bool fadeoutconfirm;

    //funions del jugador
    public void setHealth(int valor)
    {
        vida +=valor;
        if (barra != null)
        {
            barra[0].GetComponent<Animator>().SetInteger("health",vida);
        }
        
        if (vida <= 0)
        {
            lose();
        }
        else if(vida>7)
        {
            vida = 7;
        }
    }
    public void setlvl(int valor)
    {
        lvl +=valor;
    }
    public void setStage(int valor)
    {
        currentscreen =valor;
    }
    public int getStage()
    {
        return currentscreen;
    }
    public float getVida()
    {
        return vida;
    }
    public float getDmg()
    {
        return dmg;
    }
    public int getlvl()
    {
        return lvl;
    }
    public void lose(){
        transition.GetComponent<Animator>().SetBool("on",true);
        //camiar a la pantalla de perde
    }

    public void playText(string text,bool fadeout, bool stopcamera)
    {
        if (fadeout)
        {
            fadeoutconfirm = fadeout;
            transition.GetComponent<Animator>().SetBool("on",true);
        }
        if (stopcamera)
        {
            camerastop = stopcamera;
            
        }
        camara.stop();
        if (player !=null)
        {
            player.enable(false);
        }
        else if(playeralt !=null)
        {
            playeralt.enable(false);
        }
        
        dialogue.StartDialogue(text);
        
    }
    public void stopText()
    {
            if (fadeoutconfirm)
            {
                transition.GetComponent<Animator>().SetBool("on",false);
        }
            else
            {
                fadeoutconfirm = false;
            }
            
            if (player !=null)
            {
                player.enable(true);
            }
            else{playeralt.enable(true);}
            if (!camerastop)
            {
                camara.move();
            }
        
        
    }
    public void quickreset()
    {
        camara.resetFondo();
    }
    private void Awake()
    {
        // Patrón singleton: solo puede existir un GameManager a la vez.
        if (Instancia != null && Instancia != this)
        {
            Instancia = this;
            //Destroy(this.gameObject);
            return;
        }
        Instancia = this;
        DontDestroyOnLoad(this.gameObject); // Sobrevive al cambio de escena
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (player!=null||playeralt!=null)
        {
            if (!dialogue.getStatus())
            {
                stopText();
            }
        }
        
    }
    public void setBarra(GameObject[] newbarra)
    {
        barra = newbarra;
    }
    public void setDialogue(DialogueManager newDialogue)
    {
        dialogue = newDialogue;
    }
    public void setPlayer(PlayerController newPlayer)
    {
        player = newPlayer;
    }
    public void setPlayerAlt(PlayerControllerAlt newPlayer)
    {
        playeralt = newPlayer;
    }
    public void setCamara(CameraManager newbCamara)
    {
        camara = newbCamara;
    }
    public void setTransition(GameObject newTransition)
    {
        transition = newTransition;
    }
}
