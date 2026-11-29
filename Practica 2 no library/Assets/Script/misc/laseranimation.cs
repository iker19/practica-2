using UnityEngine;

public class laseranimation : MonoBehaviour
{
    [SerializeField] private headmanager boss;
    [SerializeField] private boss boss2;

    public void turnonlaser()
    {
        if (boss != null)
        {
            GetComponent<Animator>().SetBool("on",false);
            boss.turnonlaser();
        }
        else
        {
            GetComponent<Animator>().SetBool("on",false);
            boss2.turnonlaser();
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
