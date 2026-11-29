

using UnityEngine;
using UnityEngine.InputSystem.Controls;

public class enemy5 : MonoBehaviour
{
    [SerializeField] private int speed;
    [SerializeField] private Sprite projectileSprites;
    [SerializeField] private bool state;
    private Rigidbody2D body;
    private GameObject player;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.FindGameObjectsWithTag("Player")[0];
        
        body = GetComponent<Rigidbody2D>();
        body.linearVelocityX = speed;
    }

    // Update is called once per frame
    void Update()
    {
        if (GetComponent<enemybase>().getActive()&&!GetComponent<enemybase>().getEntering()
        )
        {
            transform.GetChild(1).position = new Vector2(player.transform.position.x,player.transform.position.y);
            Vector3 targetPos = player.transform.position;
            Vector3 thisPos = transform.position;
            targetPos.x = targetPos.x - thisPos.x;
            targetPos.y = targetPos.y - thisPos.y;
            float angle = Mathf.Atan2(targetPos.y, targetPos.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(new Vector3(0, 0, angle+180));
            
        }
        
    }
}
