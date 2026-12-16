Console.Clear();
string again = "a";
// .ToLower() převede vstup na malá písmena, takže program bude pokračovat při zadávání "a" tak i "A"
while(again.ToLower() == "a" )
{
    Console.WriteLine();
    Console.Clear();
    Console.WriteLine("******************************************");
    Console.WriteLine("**************** Wordle ******************");
    Console.WriteLine("******************************************");
    Console.WriteLine("******************************************");
    Console.WriteLine("******************************************");
    Console.WriteLine("******************************************");

    // Slovník 5písmenných slov uložený v poli
    string[] slova = {"APPLE", "HOUSE", "TRAIN", "LIGHT", "WORLD","GHOST", "PLANT", "BRAIN", "WATER", "SMILE"};
    Random nahoda = new Random();
    bool barevnyRezim = true; // true = barvy, false = text
    bool konecProgramu = false;
    while (!konecProgramu)
    {
        Console.Clear();
        Console.WriteLine("Režim zobrazení: " + (barevnyRezim ? "BAREVNÝ" : "TEXTOVÝ")); // Vypíše do konzole aktuální stav nastavení zobrazení
        Console.WriteLine("1. Hrát hru");
        Console.WriteLine("2. Změnit zobrazení (Barvy / Text)");
        Console.WriteLine("3. Jak hrát");
        Console.WriteLine("4. Konec");
        Console.Write("Vyberte možnost: ");
        string volba = (Console.ReadLine() ?? "").Trim();  // .Trim() navíc odstraní náhodné mezery před a za vstupem
        if (volba == "1")
        {
        // Zde bude kód hry
        }
        else if (volba == "2")
        {
        barevnyRezim = !barevnyRezim;
        }
        else if (volba == "3")
        {
        Console.WriteLine("Návod ke hře...");
        }
        else if (volba == "4")
        {
        konecProgramu = true;
        }
        else
        {
        // Zachytí písmena, čísla mimo 1–4 i prázdný vstup
        Console.WriteLine("Neplatná volba! Zadejte číslo 1 až 4.");
        Console.WriteLine("Stiskněte libovolnou klávesu...");
        Console.ReadKey();
        }
    }



    // Dotaz směrem k uživateli na opakování
    Console.WriteLine();
    Console.WriteLine();
    Console.WriteLine("Pro opakování programu stiskněte klávesu a. Následně potvrďte klávesou Enter. ");
    Console.WriteLine("Jakokouli jinou klávesou program ukončíte.");
    Console.WriteLine();
    Console.Write("Chcete program spustit znovu? ");
    again = Console.ReadLine() ?? "";

}