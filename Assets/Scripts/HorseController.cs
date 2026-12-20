using UnityEngine;

public class HorseController : PlayerController
{
    void Awake()
    {
        Speed = 30f;
        gravityModifier = 3f;
        jumpForce = 13f;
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
