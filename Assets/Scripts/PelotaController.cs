using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PelotaController : MonoBehaviour
{
    Rigidbody2D rb;
    AudioSource sfx;
    int hitCount;
    int brickCount;
    Vector3 paddlesize;
    int SceneId;


    [SerializeField] float force;
    [SerializeField] float forceHit = 2;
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
        {"LimiteDer"}
    };

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SceneId = SceneManager.GetActiveScene().buildIndex;
        rb = GetComponent<Rigidbody2D>();
        sfx = GetComponent<AudioSource>();
        sfx.PlayOneShot(startSFX);
        paddlesize = paddle.transform.localScale;
        StartCoroutine(ThrowBall());
        Debug.Log(hitCount);
    }

    IEnumerator ThrowBall()
    {
        // Esperar por el delay
        yield return new WaitForSeconds(delay);

        if (GameManager.Life > 0)
        {
            transform.position = Vector3.zero;
            rb.linearVelocity = Vector2.zero;

            float dirY = -1.0f;
            float dirX = Random.Range(0, 2) == 0 ? -1 : 1;
            Vector2 dir = new Vector2(dirX, dirY);
            dir.Normalize();

            // Añadir la fuerza establecida
            rb.AddForce(dir * force, ForceMode2D.Impulse);
        }
        else
        {
            GameManager.CheckHiScore();
            SceneManager.LoadScene(0);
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
            GameManager.UpdateLifes(-1);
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
        GameManager.UpdateScore(bricks[brick.gameObject.tag]);
        Destroy(brick.gameObject);
        brickCount++;

        if (brickCount == GameManager.Bricks[SceneId])
        {
            this.gameObject.SetActive(false);
            Invoke("ChangeScene", 3);
        }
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

    void ChangeScene()
    {
        int newSceneId = SceneId + 1;
        if (newSceneId == GameManager.Bricks.Count) { newSceneId = 0; }
        GameManager.CheckHiScore();
        SceneManager.LoadScene(newSceneId);
    }

}
