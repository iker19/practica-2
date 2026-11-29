
using UnityEngine;

public class CameraManager : MonoBehaviour
{
    [SerializeField] float speed;
    [SerializeField] fondo fondo;
    [SerializeField] bool followplayer;
    [SerializeField] int ofsety;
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
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.FindGameObjectsWithTag("Player")[0];
        stoped=false;
    }
    public void resetFondo()
    {
        fondo.transform.localPosition = new Vector3(2,0,30);
    }

    // Update is called once per frame
    void Update()
    {
        if (!stoped&&followplayer)
        {
            Vector3 playerpoint = new Vector3(player.transform.position.x,player.transform.position.y+ofsety, transform.position.z);
            transform.position = playerpoint;
            
        }
        if (!stoped&&!followplayer)
        {
            transform.Translate(Vector2.right*Time.deltaTime*speed);
        }
    }
}
