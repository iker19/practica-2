using UnityEngine;

public class piedras : MonoBehaviour
{
    private float rotation;
    private float speed;
    private int direction;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rotation = 0;
        speed = Random.Range(10,30);
        if (Random.Range(0,100)>=51)
        {
            direction = 1;
        }
        else{direction = -1;}
    }

    // Update is called once per frame
    void Update()
    {
        rotation += Time.deltaTime*speed;
        transform.rotation = Quaternion.Euler(new Vector3(0, 0, rotation*direction));
    }
}
