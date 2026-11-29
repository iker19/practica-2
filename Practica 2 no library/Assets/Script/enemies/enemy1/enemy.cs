

using UnityEngine;
using UnityEngine.InputSystem.Controls;

public class enemy : MonoBehaviour
{
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Transform projectilespawn;
    [SerializeField] private Sprite projectileSprites;
    [SerializeField] private bool state;
    [SerializeField] private int shotspeed;

    private float time;

    
    public void shoot()
    {
        GameObject proyectil = Instantiate(projectilePrefab, projectilespawn.position, projectilespawn.rotation);
        Projectile script = proyectil.GetComponent<Projectile>();
        script.fire(0,shotspeed,projectilespawn.up,2,false,state,projectileSprites);
        GetComponents<AudioSource>()[1].Play();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (GetComponent<enemybase>().getActive())
        {
            time+=Time.deltaTime;
            if (GetComponent<enemybase>().getInverted())
            {
                transform.rotation = Quaternion.Euler(0,180,0);
            }
            if (time >1)
            {
                time = 0;
                shoot();
                
            }
            
        }
        
    }
}
