Console.Clear();
Console.WriteLine("******************************************");
Console.WriteLine("**************** Wordle ******************");
Console.WriteLine("******************************************");
Console.WriteLine("******************************************");
Console.WriteLine("******************************************");
Console.WriteLine("******************************************");
Console.Write("Stiskněte libovolnou klávesu pro vstup do menu:");
Console.ReadKey();

// Slovníky slov uložený v poli
string[] slova4 = { "BOOK", "TREE", "STAR", "FIRE", "WIND", "MOON", "FISH", "SHIP", "GOLD", "TIME" };
string[] slova5 = { "APPLE", "HOUSE", "TRAIN", "LIGHT", "WORLD", "GHOST", "PLANT", "BRAIN", "WATER", "SMILE" };
string[] slova6 = { "PLANET", "ORANGE", "CASTLE", "FRIEND", "ROCKET", "SUMMER", "WINTER", "BRIDGE", "FOREST", "SILVER" };
Random nahoda = new Random(); // Vytvoření generátoru náhodných čísel
bool barevnyRezim = true; // true = barvy, false = text
bool konecProgramu = false;

while (!konecProgramu)
{
    Console.Clear();
    Console.WriteLine("Režim zobrazení: " + (barevnyRezim ? "BAREVNÝ" : "TEXTOVÝ")); // Vypíše do konzole aktuální stav nastavení zobrazení
    Console.WriteLine("1. Hrát hru...");
    Console.WriteLine("2. Změnit zobrazení (Barvy / Text)");
    Console.WriteLine("3. Jak hrát");
    Console.WriteLine("4. Konec");
    Console.Write("Vyberte možnost: ");
    string volba = (Console.ReadLine() ?? "").Trim();  // .Trim() navíc odstraní náhodné mezery před a za vstupem

    if (volba == "1")
    {
        Console.Clear();
        // [PŘIDÁNO] Nabídka pro výběr délky slova před začátkem hry
        string[] zvolenySlovnik = null;
        while (zvolenySlovnik == null)
        {
            Console.WriteLine("=== VÝBĚR DÉLKY SLOVA ===");
            Console.WriteLine("1. 4 písmena (Lehká)");
            Console.WriteLine("2. 5 písmen (Střední)");
            Console.WriteLine("3. 6 písmen (Těžká)");
            Console.Write("Vyberte délku slova (1-3): ");
            string volbaDelky = (Console.ReadLine() ?? "").Trim();

            if (volbaDelky == "1") zvolenySlovnik = slova4;
            else if (volbaDelky == "2") zvolenySlovnik = slova5;
            else if (volbaDelky == "3") zvolenySlovnik = slova6;
            else
            {
                Console.Clear();
                Console.WriteLine("Neplatná volba! Zadejte číslo 1 až 3.");
                Console.WriteLine();
                Console.Write("Stiskněte libovolnou klávesu pro návrat do menu: ");
                Console.ReadKey(); // Počká na stisk jakékoliv klávesy, než se program vrátí zpět do menu.
            }
        }

        Console.Clear();
        // Zde bude kód hry
        string tajneSlovo = zvolenySlovnik[nahoda.Next(zvolenySlovnik.Length)].ToUpper(); // Vybere náhodné slovo z pole a převede ho na velká písmena
        int maxPokusu = 6;
        int aktualniPokus = 0;
        bool vyhral = false;
        bool napovedaPouzita = false;
        Console.WriteLine($"Hádáte slovo na {tajneSlovo.Length} písmen."); // Informace o délce aktuálního slova pro hráče
        Console.WriteLine("Tip: Pro nápovědu zadejte '?' (stojí 1 pokus).");

            while (aktualniPokus < maxPokusu && !vyhral) // Hlavní herní smyčka (dokud nevyhrál nebo nedojde k vyčerpání pokusů)
            {
                Console.Write($"Pokus {aktualniPokus + 1}/{maxPokusu}: ");
                // Načte vstup, odstraní mezery, převede na velká písmena a ošetří prázdný vstup
                string tip = Console.ReadLine()?.Trim().ToUpper() ?? ""; 
                    if (tip == "?")
                    {
                        if (napovedaPouzita)
                            {
                                Console.WriteLine("Nápovědu už jste v této hře vyčerpal!");
                            }
                            else
                            {
                                napovedaPouzita = true;
                                aktualniPokus++;
                                int nahodnyIndex = nahoda.Next(tajneSlovo.Length);
                                Console.WriteLine($"NÁPOVĚDA: Na {nahodnyIndex + 1}. pozici je písmeno '{tajneSlovo[nahodnyIndex]}'.");
                            }
                        continue;
                    }
                    if (tip.Length != tajneSlovo.Length)
                    {
                        Console.WriteLine($"Slovo musí mít přesně {tajneSlovo.Length} písmen!");
                    }
                    else  // Když má slovo správnou délku
                    {
                        aktualniPokus++; 
                        if (barevnyRezim) // Pokud je nastaven barevný režim
                        {   
                            for (int i = 0; i < tip.Length; i++) //Cyklus pro vyhodnocení každého písmena ve slově
                            {
                                if (tip[i] == tajneSlovo[i])
                                {
                                    Console.ForegroundColor = ConsoleColor.DarkGreen; //Jestliže je písmeno na správném místě ve slově
                                }
                                else if (tajneSlovo.Contains(tip[i])) //.Contains(): Jestliže písmeno je vtajném slově
                                {
                                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                                }
                                else
                                {
                                    Console.ForegroundColor = ConsoleColor.DarkGray; // Jestliže písmeno ve slově vůbec není
                                }
                                Console.Write($" {tip[i]}"); // Vypíše samotné písmeno nastavenou barvou
                                Console.ResetColor();
                                Console.Write(" ");
                            }
                        } 
                        else // Pokud je nastaven textový režim
                        {
                            for (int i = 0; i < tip.Length; i++) //Cyklus pro vyhodnocení každého písmena ve slově
                            {
                                if (tip[i] == tajneSlovo[i])
                                {
                                    Console.WriteLine($" {tip[i]} - SPRÁVNĚ"); // Jestliže je písmeno na správném místě ve slově
                                }
                                else if (tajneSlovo.Contains(tip[i])) //.Contains(): Jestliže písmeno je vtajném slově
                                {
                                    Console.WriteLine($" {tip[i]} - JINDE");
                                }
                                else
                                {
                                    Console.WriteLine($" {tip[i]} - ŠPATNĚ"); // Jestliže písmeno ve slově vůbec není
                                }
                            }
                        }
                    }
                Console.WriteLine();
                    if (tip == tajneSlovo) // Jestliže hráč uhodl slovo
                    {
                        vyhral = true;
                    }
            }

        Console.WriteLine();
            if (vyhral)
            {
                Console.WriteLine($"Gratulujeme! Uhodli jste slovo {tajneSlovo} na {aktualniPokus}. pokus.");
            }
            else
            {
                Console.WriteLine($"Prohráli jste! Tajné slovo bylo: {tajneSlovo}");
            }
        Console.Write("Stiskněte libovolnou klávesu pro návrat do menu:");
        Console.ReadKey();
    }
    else if (volba == "2")
    {
        barevnyRezim = !barevnyRezim;
    }
    else if (volba == "3")
    {
        Console.Clear();
        Console.WriteLine("=== JAK HRÁT ===");
        Console.WriteLine("Cílem hry je uhodnout tajné 5písmenné slovo na (4 až 6 písmen dle výběru) 6 pokusů.");
        Console.WriteLine();
        Console.WriteLine("Vyhodnocení písmen textově po každém pokusu:");
        Console.WriteLine(" SPRÁVNĚ: Písmeno je ve slově a na správném místě.");
        Console.WriteLine(" JINDE: Písmeno ve slově je, ale na jiném místě.");
        Console.WriteLine(" ŠPATNĚ: Písmeno ve slově vůbec není.");
        Console.WriteLine();
        Console.WriteLine("Vyhodnocení písmen barevně po každém pokusu:");
        Console.WriteLine(" ZELENÁ: Písmeno je ve slově a na správném místě.");
        Console.WriteLine(" ŽLUTÁ: Písmeno ve slově je, ale na jiném místě.");
        Console.WriteLine(" ŠEDÁ: Písmeno ve slově vůbec není.");
        Console.WriteLine();
        Console.WriteLine("Speciální funkce:");
        Console.WriteLine(" Zobrazení: V hlavním menu lze přepínat mezi barevným a textovým režimem.");
        Console.WriteLine(" Jak hrát: V hlavním menu lze kliknout na možnost 'Jak hrát' pro zobrazení návodu.");
        Console.WriteLine(" Nápověda: Během hry si můžete odhalit jedno správné písmeno (stojí 1 pokus). Můžete ji použít pouze jednou za hru.");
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
Console.Clear();