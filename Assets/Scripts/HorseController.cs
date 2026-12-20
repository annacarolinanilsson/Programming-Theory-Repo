using UnityEngine;

public class HorseController : PlayerController
{
    void Awake()
    {
        Speed = 28f;
        gravityModifier = 3.5f;
        jumpForce = 14f;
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
            if (collision.gameObject.name != "Log Jump(Clone)")
            {
                GameOver();
            }
        }
    }
}
