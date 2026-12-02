namespace CharacterInventory;
/*
    CONSIGNES
    Créer trois tableaux : 
        1. itemNames
        2. itemQuantities
        3. itemValues
    
    Donner une valeur pour 4 élements dans chacun de ses tableaux
    S'assurer que les valeurs soient ordonnées pour en faire des tableaux parallèles
    Afficher tout l'inventaire
    Calculer le nombre total d'éléments dans l'inventaire
    Calculer la valeur totale de l'inventaire en pièces d'or (basé sur le 3e tableau)
    Afficher le nom de l'élément le plus cher de l'inventaire
 */
class Program
{
    static void Main(string[] args)
    {
        string[] itemNames = ["Feedback Resonator", "Titanium", "Copper", "Glass"];
        int[] itemQuantities = [1, 5, 4, 2];
        float[] itemValues = [1000f, 10f, 12f, 60f];

        int totalItems = 0;
        float totalItemsValue = 0f;
        int mostExpensiveItem = 0;

        Console.WriteLine("------ INVENTORY ------");
        for (int i = 0; i < itemNames.Length; i++)
        {
            Console.WriteLine($"{itemNames[i]} : {itemQuantities[i]} / {itemValues[i]}$/u");
            totalItems += itemQuantities[i];
            totalItemsValue += itemValues[i] * itemQuantities[i];

            if (itemValues[mostExpensiveItem] < itemValues[i])
            {
                mostExpensiveItem = i;
            }
            
        }
        Console.WriteLine("-----------------------");

        Console.WriteLine("\n------ STATS ------");
        Console.WriteLine("Total items in inventory : " + totalItems);
        Console.WriteLine("Total items value in inventory : " + totalItemsValue);
        Console.WriteLine("Most expensive item in inventory : " + itemNames[mostExpensiveItem]);
        Console.WriteLine("-------------------");
    }
}