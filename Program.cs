namespace Matrici_2_
{
    internal class Program
    {
        static bool controlloIntervallo(int[,] matrice, int n, int m)
        {
            for (int i = 0; i < matrice.GetLength(0); i++)
            {
                for (int j = 0; j < matrice.GetLength(1); j++)
                {
                    if (matrice[i, j] < n && matrice[i, j] > m)
                    {
                        return false;
                    }
                }
            }

            return true;
        }
        static bool diagonaliUguali(int[,] matrice)
        {
            int sommaP = 0, sommaS = 0;
            int c = 2;
            for (int i = 0; i < matrice.GetLength(0); i++)
            {
                sommaP = sommaP + matrice[i, i];
                sommaS = sommaS + matrice[i, c];
                c = c - 1;
            }
            if (sommaP == sommaS)
            {
                return true;
            }
            return false;
        }
        static bool bordiUguali(int[,] matrice)
        {
            int valore = matrice[0, 0];
            int righe = matrice.GetLength(0);
            int colonne = matrice.GetLength(1);

            for (int i = 0; i < righe; i++)
            {
                if (matrice[i, 0] != valore || matrice[i, colonne - 1] != valore)
                {
                    return false;
                }
            }

            for (int j = 0; j < colonne; j++)
            {
                if (matrice[0, j] != valore || matrice[righe - 1, j] != valore)
                {
                    return false;
                }
            }

            return true;
        }
        static bool sommaPalindromaRiga(int[,] matrice)
        {
            int righe = matrice.GetLength(0);
            int colonne = matrice.GetLength(1);

            for (int i = 0; i < righe / 2; i++)
            {
                int somma1 = 0;
                int somma2 = 0;

                for (int j = 0; j < colonne; j++)
                {
                    somma1 = somma1 + matrice[i, j];
                    somma2 = somma2 + matrice[righe - 1 - i, j];
                }

                if (somma1 != somma2)
                {
                    return false;
                }
            }

            return true;
        }
        static void Main(string[] args)
        {

            int[,] matrice1 = {
              {1,2,3},
              {4,5,6},
              {7,8,9}};
            int n = 1;
            int m = 1;
            Console.WriteLine(controlloIntervallo(matrice1, n, m));
            Console.WriteLine(diagonaliUguali(matrice1));
            Console.WriteLine(bordiUguali(matrice1));
            Console.WriteLine(sommaPalindromaRiga(matrice1));
        }

    }
}