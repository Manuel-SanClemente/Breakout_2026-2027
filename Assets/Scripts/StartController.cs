using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StartController : MonoBehaviour
{
    [SerializeField] Transform paddle;
    [SerializeField] GameObject ball;
    [SerializeField] float duration;

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.Space)) { StartCoroutine("GameStart"); }
        if (Input.GetKey(KeyCode.Escape)) { Application.Quit(); }
    }

    IEnumerator GameStart()
    {
        ball.SetActive(false);
        Vector3 startScale = paddle.localScale;
        Vector3 finalScale = new Vector3(1.2f, startScale.y, startScale.z);
        Debug.Log(startScale);
        Debug.Log(finalScale);
        GameManager.SetScore(0);
        GameManager.SetLifes(3);
        float t = 0;
        while (t < duration)
        {
            t += Time.deltaTime;
            paddle.localScale = Vector3.Lerp(startScale, finalScale, t / duration);
            yield return null;
        }
        SceneManager.LoadScene(1);
    }
}
