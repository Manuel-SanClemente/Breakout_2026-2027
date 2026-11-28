using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StartController : MonoBehaviour
{
    [SerializeField] Transform paddle;
    [SerializeField] GameObject ball;
    [SerializeField] TextMeshProUGUI title;
    [SerializeField] TextMeshProUGUI instructions;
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
            float alpha = Mathf.Lerp(1f, 0f, t/duration);
            instructions.color = new Color(instructions.color.r, instructions.color.g, instructions.color.b, alpha);
            title.color = new Color(title.color.r, title.color.g, title.color.b, alpha);
            paddle.localScale = Vector3.Lerp(startScale, finalScale, t / duration);
            yield return null;
        }
        SceneManager.LoadScene(1);
    }
}
