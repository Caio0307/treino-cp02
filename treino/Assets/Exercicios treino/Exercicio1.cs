using UnityEngine;

public class Exercicio1 : MonoBehaviour
{
    /*
     1. Crie um array de 10 números inteiros aleatórios pares e use um for para
mostrar todos no Console do Unity (Debug.Log).
     */

    int[] numeros = new int[] {2,10,40,22,16,12,38,54,8,24 };


    void Start()
    {
        foreach(int i in numeros)
        {
            print(i);
        }



    }

    
}
