using UnityEngine;

public class Exercicio3 : MonoBehaviour
{
    /*
     3. Crie um array com 8 notas de alunos, mostre cada nota e use for com if
para verificar se o aluno foi aprovado ou não, considerando aprovado quem
tiver nota maior ou igual a 6.
     */
  
        int[] notasAlunos = new int[] {6,4,7,1,0,10,8,5 }; 
    
    void Start()
    {
       
        

        //mostrar notas dos alunos

      
        
        
        
        foreach (int notas  in notasAlunos)
        {
           
            print(notas);

        }

        //verificando as notas

        print("______________________________");
        print("______________________________");

        for (int i = 0;  i < notasAlunos.Length; i++)
        {
            if (notasAlunos[i] > 6)
            {
                print("Aluno passou");

            }
            else
            {
                print("você reprovou");
            }
        }
           

    }

        
}
