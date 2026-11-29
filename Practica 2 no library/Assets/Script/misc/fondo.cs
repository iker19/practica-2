using UnityEngine;

public class fondo : MonoBehaviour
{
    [SerializeField] float speed;
    
    private bool status;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    public void stop()
    {
        status =false;
    }
    public void move()
    {
        status =true;
    }
    void Start()
    {
        status = true;
    }

    // Update is called once per frame
    void Update()
    {
        if (status)
        {
            transform.Translate(Vector2.right*Time.deltaTime*speed);
        }
        
    }
}
