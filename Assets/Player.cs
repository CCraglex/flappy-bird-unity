using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [SerializeField] PipeSpawner spawner;
    [SerializeField] Rigidbody2D body;
    [SerializeField] float jumpSpeed;
    [SerializeField] float maxRot;
    [SerializeField] float x;

    private float camLowerLimit;

    public bool IsClicking 
        => Mouse.current.leftButton.wasPressedThisFrame;

    private void Awake()
    {
        camLowerLimit = Camera.main.orthographicSize - 0.5f;
        OnDeath();
    }

    private void OnDeath(){
        transform.position = new(x,0);
        body.linearVelocityY = jumpSpeed;
        spawner.Restart();
    }

    private void Update()
    {
        float r = Mathf.Lerp(0,maxRot,Mathf.Abs(body.linearVelocityY) / jumpSpeed);
        body.rotation = r * Mathf.Sign(body.linearVelocityY);

        if(IsClicking)
            body.linearVelocityY = jumpSpeed;
        
        if(body.position.y < -camLowerLimit)
            OnDeath();
        else if(body.position.y > camLowerLimit)
            body.position = new(x,camLowerLimit);
    }

    private void OnTriggerEnter2D(Collider2D collision)
        => OnDeath();
}
