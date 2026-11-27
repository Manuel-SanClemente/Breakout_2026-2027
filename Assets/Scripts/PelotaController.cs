using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PelotaController : MonoBehaviour
{
    Rigidbody2D rb;
    AudioSource sfx;
    int hitCount;
    Vector3 paddlesize;

    [SerializeField] float force;
    [SerializeField] float forceHit = 2;
    [SerializeField] float delay;
    [SerializeField] GameObject paddle;
    [SerializeField] GameManager gm;

    [SerializeField] AudioClip brickSFX;
    [SerializeField] AudioClip paddleSFX;
    [SerializeField] AudioClip wallSFX;
    [SerializeField] AudioClip startSFX;
    [SerializeField] AudioClip failSFX;

    Dictionary<string, int> bricks = new Dictionary<string, int>
    {
        {"Ladrillo-A",1},
        {"Ladrillo-V",2},
        {"Ladrillo-R",5},
        {"Ladrillo-N",10}
    };

    ArrayList walls = new ArrayList
    {
        {"LimiteIzq"},
        {"LimiteDer"}
    };

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sfx = GetComponent<AudioSource>();
        sfx.PlayOneShot(startSFX);
        paddlesize = paddle.transform.localScale;
        StartCoroutine(ThrowBall());
    }

    IEnumerator ThrowBall()
    {
        // Esperar por el delay
        yield return new WaitForSeconds(delay);

        if (gm.IsRunning())
        {
            // Resetear posición y velocidad de la pelota
            transform.position = Vector3.zero;
            rb.linearVelocity = Vector2.zero;

            // Establecer fuerza de dirección de pelota
            float dirY = -1.0f; // Para que se dirigia hacia abajo siempre
            float dirX = Random.Range(0, 2) == 0 ? -1 : 1; // Para lanzarlo en un angulo aleatorio.
            Vector2 dir = new Vector2(dirX, dirY);
            dir.Normalize();

            // Añadir la fuerza establecida
            rb.AddForce(dir * force, ForceMode2D.Impulse);
        }
    }

    void OnCollisionEnter2D(Collision2D col)
    {
        if (bricks.ContainsKey(col.gameObject.tag)) { DestroyBrick(col); }
        if (walls.Contains(col.gameObject.tag)) { sfx.PlayOneShot(wallSFX); }
        if (col.gameObject.tag == "Pala") { PaddleBounce(col); }
        if (col.gameObject.tag == "LimiteSup") { HalfPaddle(true); }
    }

    void OnTriggerEnter2D(Collider2D col)
    {
        if (col.tag == "LimiteInf")
        {
            sfx.PlayOneShot(failSFX);
            gm.UpdateLifes(-1);
            HalfPaddle(false);
            StartCoroutine(ThrowBall());
        }
    }

    void PaddleBounce(Collision2D paddle)
    {
        sfx.PlayOneShot(paddleSFX);
        Vector3 paddlecontacts = paddle.gameObject.transform.position;
        Vector2 contact = paddle.GetContact(0).point;

        if ((rb.linearVelocity.x < 0 && contact.x > paddlecontacts.x) || (rb.linearVelocity.x > 0 && contact.x < paddlecontacts.x)) { rb.linearVelocityX = -rb.linearVelocity.x; }

        hitCount++;
        if (hitCount % 4 == 0) { rb.AddForce(rb.linearVelocity.normalized * forceHit, ForceMode2D.Impulse); }
    }

    void DestroyBrick(Collision2D brick)
    {
        sfx.PlayOneShot(brickSFX);
        gm.UpdateScore(bricks[brick.gameObject.tag]);
        Destroy(brick.gameObject);
    }

    void HalfPaddle(bool halved)
    {
        if (halved == true)
        {
            float newsize = paddlesize.x / 2;
            paddle.transform.localScale = new Vector3(newsize, paddlesize.y, paddlesize.z);
        }

        if (halved == false)
        {
            paddle.transform.localScale = new Vector3(paddlesize.x, paddlesize.y, paddlesize.z);
        }
    }

}
