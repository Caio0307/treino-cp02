using UnityEngine;

public class Exercicio4 : MonoBehaviour
{
    /*
     4. Use um while para contar de 1 até 20 e mostrar cada número no Console.
Durante a contagem, use if para verificar quantos números são múltiplos
de 3. No final, mostre a quantidade encontrada.
     */

    void Start()
    {
        int numerosMultiplos = 0;
        int i = 0;
        
        while (i < 20)
        {
            i++;
           // print(i);


            if(i % 3 == 0)
            {
                print(i);
                
                numerosMultiplos++;
                
               


            }


        }

        print("Quantidade de números multiplos de três:  " + numerosMultiplos);
    }

   
}
