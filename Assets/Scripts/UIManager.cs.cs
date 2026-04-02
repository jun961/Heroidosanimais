using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public Text pontosText;

    void Update()
    {
        pontosText.text = "Pontos: " + GameManager.instance.pontos;
    }
}