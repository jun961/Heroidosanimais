using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed = 5f;

    void Update()
    {
        float h = Input.GetAxis("Horizontal"); // A e D
        float v = Input.GetAxis("Vertical");   // W e S

        Vector3 move = new Vector3(h, 0, v);

        transform.Translate(move * speed * Time.deltaTime, Space.World);
    }
}