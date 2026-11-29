using UnityEngine;

public class testminimanager : MonoBehaviour
{
    [SerializeField] private headmanager boss;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        boss.startFight();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
