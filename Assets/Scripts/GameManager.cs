using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public int pontos = 0;
    public int animaisResgatados = 0;

    void Awake()
    {
        instance = this;
    }

    public void AddPoints(int valor)
    {
        pontos += valor;
        animaisResgatados++;

        Debug.Log("Pontos: " + pontos);
        Debug.Log("Animais resgatados: " + animaisResgatados);

        CheckWin();
    }

    void CheckWin()
    {
        if (animaisResgatados >= 3)
        {
            Debug.Log("MISSÃO CONCLUÍDA! 🏆");
        }
    }
}