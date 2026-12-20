using UnityEngine;

public class DogController : PlayerController
{
    void Awake()
    {
        Speed = 20f;
        gravityModifier = 2.5f;
        jumpForce = 11f;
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
            if (collision.gameObject.name != "Horse Jump(Clone)")
            {
                GameOver();
            }
        }
    }
}
