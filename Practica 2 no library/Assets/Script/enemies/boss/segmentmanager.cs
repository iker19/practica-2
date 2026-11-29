using Unity.VisualScripting;
using UnityEngine;

public class segmentmanager : MonoBehaviour
{

    [SerializeField] private bool state;
    [SerializeField] private Sprite[] attacks;
    [SerializeField] private GameObject[] lasers;
    [SerializeField] private Transform[] points;
    [SerializeField] private headmanager boss;
    [SerializeField] private GameObject projectileprefab;
    [SerializeField] private int shotspeed;
    [SerializeField] private GameObject explosion;
    private int mode = 0;
    private float time = 0;
    public void damage(float value)
    {
        boss.damage(value);
    }
    public void setMode(int newmode)
    {
        mode = newmode;
    }
    public void setStatus(bool newstatus)
    {
        state = newstatus;
    }
    public bool getStatus()
    {
        return state;
    }
    public void destroy()
    {
        Destroy(lasers[0]);
        Destroy(lasers[1]);
        mode = 0;
    }
    public void explode()
    {
        Instantiate(explosion, transform.position, transform.rotation);
        Destroy(gameObject);
    }
    public void resetmode()
    {

        foreach (var item in lasers)
        {
            Debug.Log("reset");
            item.GetComponent<SpriteRenderer>().color = new Color(1.0f, 1.0f, 1.0f, 0f);
            item.GetComponent<SpriteRenderer>().sprite = null;
            item.GetComponent<Animator>().SetBool("on", false);
            item.transform.GetChild(0).GetComponent<SpriteRenderer>().sprite = null;
            item.transform.GetChild(0).GetComponent<SpriteRenderer>().color = new Color(1.0f, 1.0f, 1.0f, 0f);
            item.GetComponent<Laser>().fire(true, state);
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        resetmode();
    }

    // Update is called once per frame
    void Update()
    {
        if (boss.getActive())
        {
            GetComponent<Animator>().SetBool("status", state);
            switch (mode)
            {
                case 0:
                    //nothing
                    break;
                case 1:
                    //shoots normally up and down
                    time += Time.deltaTime;
                    if (time > 0.75)
                    {
                        foreach (var item in lasers)
                        {

                            item.GetComponent<Laser>().fire(true, state);
                        }
                        time = 0;
                        int bullettipe = 0;
                        if (!state)
                        {
                            bullettipe = 1;
                        }
                        GameObject proyectil = Instantiate(projectileprefab, points[0].position, points[0].rotation);
                        Projectile script = proyectil.GetComponent<Projectile>();
                        script.fire(0, shotspeed, points[0].up, 3, false, state, attacks[bullettipe]);
                        GameObject proyectil2 = Instantiate(projectileprefab, points[1].position, points[1].rotation);
                        Projectile script2 = proyectil2.GetComponent<Projectile>();
                        script2.fire(0, shotspeed, points[1].up, 3, false, state, attacks[bullettipe]);
                        //GetComponents<AudioSource>()[1].Play();

                    }
                    break;
                case 2:
                    //shoots normally up and down
                    time += Time.deltaTime;
                    if (time > 0.40)
                    {
                        foreach (var item in lasers)
                        {

                            item.GetComponent<Laser>().fire(true, state);
                        }
                        time = 0;
                        int bullettipe = 0;
                        if (!state)
                        {
                            bullettipe = 1;
                        }
                        GameObject proyectil = Instantiate(projectileprefab, points[0].position, points[0].rotation);
                        Projectile script = proyectil.GetComponent<Projectile>();
                        script.fire(0, shotspeed, points[0].up, 3, false, state, attacks[bullettipe]);
                        GameObject proyectil2 = Instantiate(projectileprefab, points[1].position, points[1].rotation);
                        Projectile script2 = proyectil2.GetComponent<Projectile>();
                        script2.fire(0, shotspeed, points[1].up, 3, false, state, attacks[bullettipe]);
                        //GetComponents<AudioSource>()[1].Play();

                    }
                    break;
                case 3:
                    //shoots lazer
                    //movedown, animation
                    foreach (var item in lasers)
                    {
                        int bullettipe = 2;
                        if (!state)
                        {
                            bullettipe = 3;
                        }
                        item.GetComponent<SpriteRenderer>().sprite = attacks[bullettipe];
                        if (!state)
                        {
                            bullettipe = 5;
                        }
                        else { bullettipe = 4; }
                        item.GetComponent<Animator>().SetBool("on", true);
                        item.transform.GetChild(0).GetComponent<SpriteRenderer>().sprite = attacks[bullettipe];
                        item.transform.GetChild(0).GetComponent<SpriteRenderer>().color = new Color(1.0f, 1.0f, 1.0f, 1f);
                        item.GetComponent<Laser>().fire(false, state);
                    }
                    break;
            }
        }

    }
}
