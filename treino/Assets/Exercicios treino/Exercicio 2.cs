using UnityEngine;

public class Exercicio2 : MonoBehaviour
{
    /*
    2. Faça um programa que preencha um array com 5 nomes, convertendo
todos para caixa alta (maiúsculas), e use foreach para exibir cada nome na
tela.
     */

    string[] nomes = new string[] {"Caio","Lucas","Adriano","mogado","sigma"};
    
    
    void Start()
    {
        foreach(string nome in nomes)
        {
            print(nome.ToUpper());  

        }
        




    }

  
}
