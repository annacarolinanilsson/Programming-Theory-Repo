using UnityEngine;

public class MoveGround : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float speed = 30;
    private PlayerController playerControllerScript;
    private float leftBound = -15;
    void Start()
    {
        playerControllerScript = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>();
    }

    // Update is called once per frame
    void Update()
    {
        if (playerControllerScript.gameOver == false)
        {
            transform.Translate(Vector3.left * Time.deltaTime * speed);
        }

        if (transform.position.x < leftBound && transform.CompareTag("Obstacle"))
        {
            Destroy(gameObject);
        }
    }
}
