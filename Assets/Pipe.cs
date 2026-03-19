using UnityEngine;

public class Pipe : MonoBehaviour
{
    private bool canScore = true;

    private Rigidbody2D body;
    public PipeSpawner spawner;

    private void OnEnable()
    {
        canScore = true;

        if(body == null)
            body = GetComponent<Rigidbody2D>();
        
        body.transform.position = new(10,0);
        body.linearVelocityX = -2;
    }

    private void OnDisable()
    {
        body.linearVelocityX = 0;
        body.transform.position = new(0,0);   
    }

    private void Update()
    {
        if(transform.position.x < -5 && canScore)
        {
            spawner.Score += 1;
            canScore = false;
        }
        if(transform.position.x < -10)
            spawner.RemovePipe(gameObject);   
    }
}