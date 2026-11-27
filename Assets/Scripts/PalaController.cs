using UnityEngine;

public class PalaController : MonoBehaviour
{
    [SerializeField] float speed;
    [SerializeField] GameObject wallLeft;
    [SerializeField] GameObject wallRight;
    float maxLeft;
    float maxRight;

    void Start()
    {
        maxLeft = wallLeft.transform.position.x;
        maxRight = wallRight.transform.position.x;
    }

    void Update()
    {
        if (Input.GetKey(KeyCode.A) && transform.position.x > maxLeft || Input.GetKey(KeyCode.LeftArrow) && transform.position.x > maxLeft )
        {
            transform.Translate(Vector3.left * speed * Time.deltaTime);
        }
        if (Input.GetKey(KeyCode.D) && transform.position.x < maxRight || Input.GetKey(KeyCode.RightArrow) && transform.position.x < maxRight )
        {
            transform.Translate(Vector3.right * speed * Time.deltaTime);
        }
    }
}
