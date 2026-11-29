

using UnityEngine;
using UnityEngine.InputSystem.Controls;

public class enemy2 : MonoBehaviour
{
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Transform[] projectilespawn;
    [SerializeField] private Sprite projectileSprites;
    [SerializeField] private bool state;
    [SerializeField] private int shotspeed;
    private Rigidbody2D body;
    private float time;
    private GameObject player;


    public void shoot()
    {

        GameObject proyectil1 = Instantiate(projectilePrefab, projectilespawn[0].position, projectilespawn[0].rotation);
        Projectile script1 = proyectil1.GetComponent<Projectile>();
        script1.fire(0,shotspeed,projectilespawn[0].up,2,false,state,projectileSprites);

        GameObject proyectil2 = Instantiate(projectilePrefab, projectilespawn[1].position, projectilespawn[1].rotation);
        Projectile script2 = proyectil2.GetComponent<Projectile>();
        script2.fire(0,shotspeed,projectilespawn[1].up,2,false,state,projectileSprites);
        GetComponents<AudioSource>()[1].Play();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.FindGameObjectsWithTag("Player")[0];
        body = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if (GetComponent<enemybase>().getActive()&&!GetComponent<enemybase>().getEntering()
        )
        {
            time+=Time.deltaTime;
            transform.GetChild(2).position = new Vector2(transform.position.x+5,transform.position.y);
            if (time >0.2)
            {
                time = 0;
                shoot();
                
            }
            
            Vector3 targetPos = player.transform.position;
            Vector3 thisPos = transform.position;
            targetPos.x = targetPos.x - thisPos.x;
            targetPos.y = targetPos.y - thisPos.y;
            float angle = Mathf.Atan2(targetPos.y, targetPos.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(new Vector3(0, 0, angle+180));
            projectilespawn[0].transform.rotation = Quaternion.Euler(new Vector3(0, 0, angle+270));
            projectilespawn[1].transform.rotation = Quaternion.Euler(new Vector3(0, 0, angle+270));
        }
        
    }
}
