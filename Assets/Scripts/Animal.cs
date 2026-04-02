using UnityEngine;

public class Animal : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Animal resgatado!");

            GameManager.instance.AddPoints(20);

            Destroy(gameObject);
        }
    }
}