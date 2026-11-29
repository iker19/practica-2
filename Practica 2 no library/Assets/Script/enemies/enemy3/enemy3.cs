

using UnityEngine;


public class enemy3 : MonoBehaviour
{

    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Transform projectilespawn;
    [SerializeField] private Sprite projectileSprites;
    [SerializeField] private bool state;
    [SerializeField] private int shotspeed;

    private Rigidbody2D body;
    private float time;


    public void shoot()
    {
        if (GetComponent<enemybase>().getInverted())
        {
            transform.rotation = Quaternion.Euler(0, 180, 0);
            projectilespawn.transform.rotation = Quaternion.Euler(new Vector3(0, 0, -90));
            GameObject proyectil1 = Instantiate(projectilePrefab, projectilespawn.position, projectilespawn.rotation);
            Projectile script1 = proyectil1.GetComponent<Projectile>();
            script1.fire(0, shotspeed, projectilespawn.up, 2, false, state, projectileSprites);
            projectilespawn.transform.rotation = Quaternion.Euler(new Vector3(0, 0, -80));
            GameObject proyectil2 = Instantiate(projectilePrefab, projectilespawn.position, projectilespawn.rotation);
            Projectile script2 = proyectil2.GetComponent<Projectile>();
            script2.fire(0, shotspeed, projectilespawn.up, 2, false, state, projectileSprites);
            projectilespawn.transform.rotation = Quaternion.Euler(new Vector3(0, 0, -70));
            GameObject proyectil3 = Instantiate(projectilePrefab, projectilespawn.position, projectilespawn.rotation);
            Projectile script3 = proyectil3.GetComponent<Projectile>();
            script3.fire(0, shotspeed, projectilespawn.up, 2, false, state, projectileSprites);
            projectilespawn.transform.rotation = Quaternion.Euler(new Vector3(0, 0, -100));
            GameObject proyectil4 = Instantiate(projectilePrefab, projectilespawn.position, projectilespawn.rotation);
            Projectile script4 = proyectil4.GetComponent<Projectile>();
            script4.fire(0, shotspeed, projectilespawn.up, 2, false, state, projectileSprites);
            projectilespawn.transform.rotation = Quaternion.Euler(new Vector3(0, 0, -110));
            GameObject proyectil5 = Instantiate(projectilePrefab, projectilespawn.position, projectilespawn.rotation);
            Projectile script5 = proyectil5.GetComponent<Projectile>();
            script5.fire(0, shotspeed, projectilespawn.up, 2, false, state, projectileSprites);
        }
        else
        {
            projectilespawn.transform.rotation = Quaternion.Euler(new Vector3(0, 0, 90));
            GameObject proyectil1 = Instantiate(projectilePrefab, projectilespawn.position, projectilespawn.rotation);
            Projectile script1 = proyectil1.GetComponent<Projectile>();
            script1.fire(0, shotspeed, projectilespawn.up, 2, false, state, projectileSprites);
            projectilespawn.transform.rotation = Quaternion.Euler(new Vector3(0, 0, 80));
            GameObject proyectil2 = Instantiate(projectilePrefab, projectilespawn.position, projectilespawn.rotation);
            Projectile script2 = proyectil2.GetComponent<Projectile>();
            script2.fire(0, shotspeed, projectilespawn.up, 2, false, state, projectileSprites);
            projectilespawn.transform.rotation = Quaternion.Euler(new Vector3(0, 0, 70));
            GameObject proyectil3 = Instantiate(projectilePrefab, projectilespawn.position, projectilespawn.rotation);
            Projectile script3 = proyectil3.GetComponent<Projectile>();
            script3.fire(0, shotspeed, projectilespawn.up, 2, false, state, projectileSprites);
            projectilespawn.transform.rotation = Quaternion.Euler(new Vector3(0, 0, 100));
            GameObject proyectil4 = Instantiate(projectilePrefab, projectilespawn.position, projectilespawn.rotation);
            Projectile script4 = proyectil4.GetComponent<Projectile>();
            script4.fire(0, shotspeed, projectilespawn.up, 2, false, state, projectileSprites);
            projectilespawn.transform.rotation = Quaternion.Euler(new Vector3(0, 0, 110));
            GameObject proyectil5 = Instantiate(projectilePrefab, projectilespawn.position, projectilespawn.rotation);
            Projectile script5 = proyectil5.GetComponent<Projectile>();
            script5.fire(0, shotspeed, projectilespawn.up, 2, false, state, projectileSprites);
        }






        GetComponents<AudioSource>()[1].Play();

    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        body = GetComponent<Rigidbody2D>();

    }

    // Update is called once per frame
    void Update()
    {
        if (GetComponent<enemybase>().getActive() && !GetComponent<enemybase>().getEntering())
        {
            time += Time.deltaTime;
            if (GetComponent<enemybase>().getInverted())
            {
                transform.rotation = Quaternion.Euler(0, 180, 0);
            }
            if (time > 1)
            {
                time = 0;
                shoot();

            }

        }

    }
}
