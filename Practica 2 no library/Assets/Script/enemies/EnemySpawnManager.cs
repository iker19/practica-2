using System.Threading;
using UnityEngine;

public class EnemySpawnManager : MonoBehaviour
{
    [SerializeField] private GameObject enemytosummon;
    [SerializeField] private int time;
    [SerializeField] private bool inverted = false;
    //[SerializeField] private Transform[] projectilespawn;

    public void summon()
    {
        //foreach (var point in projectilespawn)
       // {
            //Instantiate(enemytosummon, point.position, point.rotation);
        //}
        for (int i = 0; i < transform.childCount; i++)
        {
            GameObject enemy = Instantiate(enemytosummon, transform.GetChild(i).position, transform.GetChild(i).rotation);
            if (time !=0)
            {
                enemy.GetComponent<enemybase>().setTimer(time);
            }
            if (inverted)
            {
                enemy.GetComponent<enemybase>().setInverted(inverted);
            }
        }
        Destroy(gameObject);
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log(collision.gameObject.CompareTag("MainCamera"));
        if (collision.gameObject.CompareTag("MainCamera"))
        {
            summon();

        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
