using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InitController : MonoBehaviour
{
    Rigidbody2D rb;
    AudioSource sfx;


    [SerializeField] float force;
    [SerializeField] float delay;
    [SerializeField] GameObject paddle;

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
        {"LimiteDer"},
        {"LimiteSup"}
    };

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sfx = GetComponent<AudioSource>();
        sfx.PlayOneShot(startSFX);
        StartCoroutine(ThrowBall());
    }

    IEnumerator ThrowBall()
    {
        yield return new WaitForSeconds(delay);

        transform.position = Vector3.zero;
        rb.linearVelocity = Vector2.zero;

        float dirY = -1.0f;
        float dirX = Random.Range(0, 2) == 0 ? -1 : 1;
        Vector2 dir = new Vector2(dirX, dirY);
        dir.Normalize();
        rb.AddForce(dir * force, ForceMode2D.Impulse);
    }

    void OnCollisionEnter2D(Collision2D col)
    {
        if (bricks.ContainsKey(col.gameObject.tag)) { sfx.PlayOneShot(brickSFX); }
        if (walls.Contains(col.gameObject.tag)) { sfx.PlayOneShot(wallSFX); }
        if (col.gameObject.tag == "Pala") { PaddleBounce(col); }
    }

    void OnTriggerEnter2D(Collider2D col)
    {
        if (col.tag == "LimiteInf")
        {
            StartCoroutine(ThrowBall());
        }
    }

    void PaddleBounce(Collision2D paddle)
    {
        sfx.PlayOneShot(paddleSFX);
        Vector3 paddlecontacts = paddle.gameObject.transform.position;
        Vector2 contact = paddle.GetContact(0).point;

        if ((rb.linearVelocity.x < 0 && contact.x > paddlecontacts.x) || (rb.linearVelocity.x > 0 && contact.x < paddlecontacts.x)) { rb.linearVelocityX = -rb.linearVelocity.x; }
    }

}
