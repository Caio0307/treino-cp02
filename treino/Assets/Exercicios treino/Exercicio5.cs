using UnityEngine;

public class Exercicio5 : MonoBehaviour
{
    [SerializeField] private int numero;




    void Update()
    {
       if(Input.anyKeyDown)
        {
            if (numero == 0 ||numero == 1 ||numero % 3 == 0 || numero % 2 == 0)
            {
                print("Nao primo");

            }
            else if (numero == 3 || numero == 2)

            {
                print("primo");
            }
            else
            {
                print("primo");
            }
        }


        
        

    }
}
