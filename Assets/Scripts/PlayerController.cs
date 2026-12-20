using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{

    private Rigidbody playerRB;
    private Animator playerAnim;
    private AudioSource playerAudio;
    public ParticleSystem explosionParticle;
    public ParticleSystem dirtParticle;
    public AudioClip crashSound;
    public AudioClip jumpSound;
    public InputAction jumpAction;
    public InputAction moveAction;
    public bool isOnGround = true;
    public bool gameOver = false;
    private float zRange = 2.5f;

    public float Speed { get; set; } = 5f;
    public float jumpForce { get; set; } = 10;
    public float gravityModifier { get; set; } = 2;

    // Start is called once before the first execution of Update after the MonoBehaviour is created

    protected virtual void Start()
    {
        // get the rigid body component from the player
        playerRB = GetComponent<Rigidbody>();
        playerAnim = GetComponent<Animator>();
        playerAudio = GetComponent<AudioSource>();
        jumpAction.Enable();
        moveAction.Enable();
        Physics.gravity = new Vector3(0, -9.81f * gravityModifier, 0);
        dirtParticle.Play();
    }

    // Update is called once per frame
    void Update()
    {
        if (jumpAction.triggered && isOnGround && !gameOver)
        {
            Jump();
        }
        if (isOnGround && !gameOver)
        {
            Move();
        }
        KeepInBounds();
    }

    virtual protected void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground") && !gameOver)
        {
            isOnGround = true;
            dirtParticle.Play();
        }
        else if (collision.gameObject.CompareTag("Obstacle"))
        {
            GameOver();
        }
    }

    protected void GameOver()
    {
        gameOver = true;
        Debug.Log("Game Over!");
        playerAnim.SetBool("Death_b", true);
        playerAnim.SetFloat("Speed_f", 0);
        explosionParticle.Play();
        dirtParticle.Stop();
        playerAudio.PlayOneShot(crashSound, 0.7f);
    }

    void KeepInBounds()
    {
        // Keep the player in bounds
        // x range
        if (transform.position.z < -zRange)
        {
            transform.position = new Vector3(transform.position.x, transform.position.y, -zRange);
        }
        if (transform.position.z > zRange)
        {
            transform.position = new Vector3(transform.position.x, transform.position.y, zRange);
        }
    }

    void Move()
    {
        Vector2 moveInput = moveAction.ReadValue<Vector2>();
        transform.Translate(Vector3.left * 5 * moveInput.y * Time.deltaTime);
    }

    void Jump()
    {
        playerRB.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        isOnGround = false;
        dirtParticle.Stop();
        playerAudio.PlayOneShot(jumpSound, 2.0f);
    }
}