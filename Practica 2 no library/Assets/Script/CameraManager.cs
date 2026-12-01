
using UnityEngine;

public class CameraManager : MonoBehaviour
{
    [SerializeField] float speed;
    [SerializeField] fondo fondo;
    [SerializeField] bool followplayer;
    [SerializeField] float ofsety;
    [SerializeField] bool zoom =false;
    private GameObject player;
    private bool stoped;
    public void stop()
    {
        fondo.stop();
        stoped=true;
    }
    public void move()
    {
        fondo.move();
        stoped=false;
    }
    public void setzoom(bool newzoom)
    {
        zoom = newzoom;
    }
    public void zoomout(bool status)
    {
        if (status&&GetComponent<Camera>().orthographicSize<7)
        {
            
            GetComponent<Camera>().orthographicSize+= 5*Time.deltaTime;
            fondo.transform.localScale=new Vector3(1.523312f,1.523312f,1.523312f);
        }
        else if(!status&&GetComponent<Camera>().orthographicSize>5)
        {
            GetComponent<Camera>().orthographicSize-= 5*Time.deltaTime;
            fondo.transform.localScale=new Vector3(1.1556f,1.1556f,1.1556f);
        }
        if (status&&ofsety<3)
        {
            ofsety+= 10*Time.deltaTime;
        }
        else if(!status&&ofsety>0)
        {
            ofsety-= 10*Time.deltaTime;
        }
        
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.FindGameObjectsWithTag("Player")[0];
        stoped=false;
    }
    public void resetFondo(){
        fondo.transform.localPosition = new Vector3(2,0,30);
    }

    // Update is called once per frame
    void Update()
    {
        if (!stoped&&followplayer)
        {
            if (zoom)
            {
                
            }
            Vector3 playerpoint = new Vector3(player.transform.position.x,player.transform.position.y+ofsety, transform.position.z);
            transform.position = playerpoint;
            
        }
        if (!stoped&&!followplayer)
        {
            transform.Translate(Vector2.right*Time.deltaTime*speed);
        }
        if (zoom)
        {
            
            zoomout(true);
        }
        else
        {
            zoomout(false);
        }
    }
}
