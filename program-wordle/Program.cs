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
        Console.Clear();
        // Zde bude kód hry
        }
        else if (volba == "2")
        {
        barevnyRezim = !barevnyRezim;
        }
        else if (volba == "3")
        {
        Console.Clear();
        Console.WriteLine("=== JAK HRÁT ===");
        Console.WriteLine("Cílem hry je uhodnout tajné 5písmenné slovo na 6 pokusů.");
        Console.WriteLine();
        Console.WriteLine("Vyhodnocení písmen textově po každém pokusu:");
        Console.WriteLine(" SPRAVNÁ POZICE: Písmeno je ve slově a na správném místě.");
        Console.WriteLine(" JINÁ POZICE: Písmeno ve slově je, ale na jiném místě.");
        Console.WriteLine(" ŠPATNÁ POZICE: Písmeno ve slově vůbec není.");
        Console.WriteLine();
        Console.WriteLine("Vyhodnocení písmen barevně po každém pokusu:");
        Console.WriteLine(" ZELENÁ: Písmeno je ve slově a na správném místě.");
        Console.WriteLine(" ŽLUTÁ: Písmeno ve slově je, ale na jiném místě.");
        Console.WriteLine(" ŠEDÁ: Písmeno ve slově vůbec není.");
        Console.WriteLine();
        Console.WriteLine("Speciální funkce:");
        Console.WriteLine(" Zobrazení: V hlavním menu lze přepínat mezi barevným a textovým režimem.");
        Console.WriteLine(" Jak hrát: V hlavním menu lze kliknout na možnost 'Jak hrát' pro zobrazení návodu.");
        Console.WriteLine(" Nápověda: Během hry si můžete odhalit jedno správné písmeno (stojí 1 pokus).");
        Console.WriteLine();
        Console.Write("Stiskněte libovolnou klávesu pro návrat do menu: ");
        Console.ReadKey(); // Počká na stisk jakékoliv klávesy, než se program vrátí zpět do menu.
        }
        else if (volba == "4")
        {
        konecProgramu = true;
        }
        else
        {
        // Zachytí písmena, čísla mimo 1–4 i prázdný vstup
        Console.WriteLine("Neplatná volba! Zadejte číslo 1 až 4.");
        Console.WriteLine("Stiskněte libovolnou klávesu pro návrat do menu: ");
        Console.ReadKey(); // Počká na stisk jakékoliv klávesy, než se program vrátí zpět do menu.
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