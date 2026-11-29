using UnityEngine;
using UnityEngine.UI;

public class spawnboss : MonoBehaviour
{
    [SerializeField] private GameObject boss;
    [SerializeField] private GameObject vida;
    [SerializeField] private AudioSource musicaboss;
    [SerializeField] private AudioSource musicanormal;
    public void startfight()
    {
        musicaboss.Play();
        musicanormal.Stop();
        vida.GetComponent<Image>().color = new Color(1.0f, 1.0f, 1.0f, 1f);
        vida.transform.GetChild(0).GetComponent<Image>().color = new Color(1.0f, 1.0f, 1.0f, 1f);
        boss.GetComponent<Animator>().SetBool("started",true);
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
