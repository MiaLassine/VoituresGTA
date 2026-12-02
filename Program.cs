//Programme : Voitures GTA
//Creator : Mia Lassine 107B
//Date : 25/11/2026

namespace VoituresGTA;
/*
    CONSIGNES
    1. Déclarer un tableau contenant cinq véhicules :
        - Banshee
        - Zentorno
        - Sultan
        - Sanchez
        - Buzzard
    2. Afficher tous les véhicules du garage avec une boucle for.
    3. Demander au joueur de saisir le numéro du véhicule qu'il souhaite remplacer (de 1 à 5).
    4. Demander le nom du nouveau véhicule.
    5. Remplacer l'ancien véhicule par le nouveau dans le tableau.
    6. Afficher le contenu actualisé du garage.
*/
class Program
{
    static void Main(string[] args)
    {
        string[] car = {"Banshee", "Zentorno", "Sultan", "Sanchez", "Buzzard"};

        Console.WriteLine("----------------------------------------------------------------------");

        for (int i = 0; i < car.Length; i++) 
        {
            Console.WriteLine((i + 1) + ". " + car[i]);
        }
        Console.WriteLine("----------------------------------------------------------------------");

        Console.WriteLine("Veuillez saisir un nombre entre 1 et 5.");
        Console.WriteLine("----------------------------------------------------------------------");
        int numberAnswer = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("----------------------------------------------------------------------");

        Console.WriteLine("Veuillez saisir un nouveau nom pour " + car[numberAnswer - 1] + ".");
        Console.WriteLine("----------------------------------------------------------------------");
        string newCarName = Console.ReadLine();
        Console.WriteLine("----------------------------------------------------------------------");

        car[numberAnswer - 1] = newCarName;

        for (int i = 0; i < car.Length; i++)
        {
            Console.WriteLine((i + 1) + ". " + car[i]);
        }
        Console.WriteLine("----------------------------------------------------------------------");
    }
}