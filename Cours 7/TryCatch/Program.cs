#region Exo 1
//Console.Write("Ecrire un mot d'au moins 10 lettres : ");
//string mot = Console.ReadLine();

//try
//{
//    MotValide(mot);
//}
//catch (Exception e)
//{
//    Console.WriteLine("Le mot ne contient pas 10 lettres.");
//}
//Console.WriteLine();

//// Limites du try catch : on ne peut pas attraper toutes les exceptions, il faut donc être précis sur le type d'exception que l'on veut attraper.
//try
//{
//    int i = 5;
//    for (int j = 1; j < 10; j++)
//    {
//        int res = i / (j - 6);
//        Console.WriteLine("Résultat: " + res);
//    }
//}
//catch (Exception e)
//{
//    Console.WriteLine(e.Message);
//}

//static void MotValide (string mot)
//{
//    if (mot != null && mot.Length >= 10)
//    {
//        Console.WriteLine("Le 10ème caractère du mot est : " + mot[9]);    
//    }
//}

#endregion

#region Exo 2

int[] tableau = new int[5];
int nb = 0;

do
{
    Console.WriteLine("Remplir un tableau");
    Console.Write("Veullez entrer un nombre : ");
    int input = int.Parse(Console.ReadLine());
    tableau[nb] = input;
    nb++;
} while (nb < 5);

Console.WriteLine("Entrez 2 nombres : ");
Console.Write("Nombre 1 : ");
int i = int.Parse(Console.ReadLine());
Console.Write("Nombre 2 : ");
int j = int.Parse(Console.ReadLine());

try
{
    for (int k = 0; k < tableau.Length; k++)
    {
        if (tableau[k] == i ) Console.WriteLine("Le nombre {0} est présent dans le tableau.", i);
        if (tableau[k] == j) Console.WriteLine("Le nombre {0} est présent dans le tableau.", j);
        if(tableau[0] == i || tableau[0] == j) throw new FirstElementException("Impossible d'accéder à l'élément 0 du tableau.");
        if(tableau[k] != i) throw new FirstNotPresentException($"Le nombre {i} n'est pas présent dans le tableau.");
        if(tableau[k] != j) throw new SecondNotPresentException($"Le nombre {j} n'est pas présent dans le tableau.");
        if (tableau[k] != i && tableau[k] != j) throw new BothNotPresentException($"Les nombres {i} et {j} ne sont pas présents dans le tableau.");
    }
}
catch (FirstElementException e)
{
    Console.WriteLine(e.Message);
}
catch (FirstNotPresentException e)
{
    Console.WriteLine(e.Message);
}
catch (SecondNotPresentException e)
{
    Console.WriteLine(e.Message);
}
catch (BothNotPresentException e)
{
    Console.WriteLine(e.Message);
}
catch (Exception e)
{
    Console.WriteLine("Une erreur s'est produite.");
}

class FirstElementException : Exception
{
    public FirstElementException(string msg) : base(msg)
    {
    }
}
class FirstNotPresentException : Exception
{
    public FirstNotPresentException(string msg) : base(msg)
    {
    }
}
class SecondNotPresentException : Exception
{
    public SecondNotPresentException(string msg) : base(msg)
    {
    }
}
class BothNotPresentException : Exception
{
    public BothNotPresentException(string msg) : base(msg)
    {
    }
}

#endregion