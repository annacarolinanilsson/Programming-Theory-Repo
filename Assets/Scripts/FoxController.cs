using UnityEngine;

public class FoxController : PlayerController
{
    void Awake()
    {
        Speed = 15f;
        jumpForce = 12f;
        gravityModifier = 2f;
    }
    override protected void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground") && !gameOver)
        {
            isOnGround = true;
            dirtParticle.Play();
        }
        else if (collision.gameObject.CompareTag("Obstacle"))
        {
            if (collision.gameObject.name == "Log Jump(Clone)")
            {
                GameOver();
            }
        }
    }
}
