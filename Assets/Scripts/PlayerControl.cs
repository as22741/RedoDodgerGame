using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerControl : MonoBehaviour
{

    public float speed;
    float startSpeed;
    public float boostedSpeed;
    InputAction moveAction;
    Rigidbody2D myBody;
    Vector2 startPosition;
    Vector2 playerPosition;
    
    public GameManager GameManager;
    public GameObject battery;
    private bool fast; //the speed power up

    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        moveAction = InputSystem.actions.FindAction("Move");
        myBody = GetComponent<Rigidbody2D>();
        startPosition = transform.position;
        startSpeed = speed; //for the player to move faster later
    }

    // Update is called once per frame
    void Update()
    {
        //moving the player with default input keys
        Vector2 input = moveAction.ReadValue<Vector2>();
        Vector2 newPosition = new Vector2(transform.position.x, transform.position.y);
        newPosition += input * speed * Time.fixedDeltaTime;
        myBody.MovePosition(newPosition);
        
        Vector2 playerPosition = transform.position;
        
        //player resets if out of bounds
        if (playerPosition.x <= -8.5f || playerPosition.x >= 8.5f)
        {
            ResetPlayerPosition();
        }

        if (playerPosition.y <= -5f  || playerPosition.y >= 5f)
        {
            ResetPlayerPosition();
        }
    }

    void ResetPlayerPosition()
    {
       playerPosition = startPosition;
       transform.position = playerPosition;
       speed = startSpeed;
       fast = false; //back to regular speed
       battery.gameObject.SetActive(true);
    }
    
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Hazard"))
        {
            ResetPlayerPosition();
            GameManager.GameOver(); //you only "end" the game if you hit a hazard
        }

        if (other.CompareTag("Victory"))
        {
            ResetPlayerPosition();
            GameManager.AddPoint();
        }

        if (other.CompareTag("Battery"))
        {
            battery.SetActive(false);
            fast = true;
            SuperSpeed();
        }
    }

    void SuperSpeed()
    {
        if (fast)
        {
            speed = startSpeed + boostedSpeed;
        }
    }
}
