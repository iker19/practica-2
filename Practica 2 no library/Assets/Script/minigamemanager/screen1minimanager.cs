using UnityEngine;

public class screen1minimanager : MonoBehaviour
{
    [SerializeField] private GameManager manager;
    [SerializeField] private GameObject transition;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        manager.setStage(0);
        transition.GetComponent<Animator>().SetBool("on",false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
