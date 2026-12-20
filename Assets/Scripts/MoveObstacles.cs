using UnityEngine;

public class MoveObstacles : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private float speed;
    private PlayerController playerControllerScript;
    private float leftBound = -15;
    private Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        playerControllerScript = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>();
        speed = playerControllerScript.Speed;

    }

    void FixedUpdate()
    {
        if (playerControllerScript.gameOver == false)
        {
            rb.MovePosition(
                rb.position + Vector3.left * speed * Time.fixedDeltaTime
            );
        }
    }

    // Update is called once per frame
    void Update()
    {

        if (transform.position.x < leftBound && transform.CompareTag("Obstacle"))
        {
            Destroy(gameObject);
        }
    }
}
