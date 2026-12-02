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
        string[] itemNames = { "Sword", "Shield", "Potion", "Armor" };
        int[] itemQuantities = { 2, 1, 6, 1};
        int[] itemValues = { 100, 50, 25, 300};
        
        int totalQuantities = 0;
        int totalValues = 0;
        int expensiveItem = 0;
        
        for (int i = 0; i < itemNames.Length; i++)
        {
            Console.WriteLine(itemNames[i] + " - " + itemQuantities[i] + " Quantity " + " - " + itemValues[i] + "coins");
            
            totalQuantities += itemQuantities[i];
            totalValues += (itemValues[i] * itemQuantities[i]);
            
            if (itemValues[i] > itemValues[expensiveItem])
            {
                expensiveItem = i;
            }
        }

        Console.WriteLine("Nombre total d'éléments dans l'inventaire : " + totalQuantities.ToString());
        
        Console.WriteLine("Valeur totale de l'inventaire : " + totalValues.ToString() + " coins");
        
        Console.WriteLine("L'élément le plus cher de l'inventaire : " + itemNames[expensiveItem]);
    }
}