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
        // Nabídka pro výběr délky slova před začátkem hry
        string[]? zvolenySlovnik = null; // Používá se nullable typ, aby bylo možné zkontrolovat, zda byl slovník vybrán
        while (zvolenySlovnik == null)
        {
            Console.WriteLine("=== VÝBĚR DÉLKY SLOVA ===");
            Console.WriteLine("1. 4 písmena");
            Console.WriteLine("2. 5 písmen");
            Console.WriteLine("3. 6 písmen");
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
            }
        }

        // Výběr herního módu (Klasický, Hard Mode, Hra na čas)
        Console.Clear();
        string herniMod = "";

        while (herniMod == "")
        {
            Console.WriteLine("=== VÝBĚR HERNÍHO MÓDU ===");
            Console.WriteLine("1. Klasický mód (bez omezení)");
            Console.WriteLine("2. Hard Mode (odhalená písmena musí být v dalších tipech)");
            Console.WriteLine("3. Hra na čas (limit 60 sekund na uhodnutí)");
            Console.Write("Vyberte mód (1-3): ");
            string volbaModu = (Console.ReadLine() ?? "").Trim();

            if (volbaModu == "1" || volbaModu == "2" || volbaModu == "3")
            {
                herniMod = volbaModu;
            }
            else
            {
                Console.Clear();
                Console.WriteLine("Neplatná volba! Zadejte číslo 1 až 3.");
            }
        }

        Console.Clear();
        // Zde bude kód hry
        string tajneSlovo = zvolenySlovnik[nahoda.Next(zvolenySlovnik.Length)].ToUpper(); // Vybere náhodné slovo z pole a převede ho na velká písmena
        int maxPokusu = 6;
        int aktualniPokus = 0;
        bool vyhral = false;
        bool napovedaPouzita = false;
        // Pomocné proměnné pro Hard Mode a Hru na čas
        char[] znamePozice = new char[tajneSlovo.Length]; // Ukládá zelená písmena na přesných pozicích
        string zlutaPismena = ""; // Ukládá všechna dosud nalezená žlutá písmena
        int casovyLimitSekund = 60;
        DateTime casStartu = DateTime.Now;
        bool casVyprsel = false;

        Console.WriteLine($"Hádáte slovo na {tajneSlovo.Length} písmen."); // Informace o délce aktuálního slova pro hráče
        if (herniMod == "2") Console.WriteLine("Mód: HARD MODE (musíte použít všechna odhalená písmena)."); 
        if (herniMod == "3") Console.WriteLine($"Mód: HRA NA ČAS (máte {casovyLimitSekund} sekund)."); 
        Console.WriteLine("Tip: Pro nápovědu zadejte '?' (stojí 1 pokus).");

            while (aktualniPokus < maxPokusu && !vyhral && !casVyprsel) // Hlavní herní smyčka (dokud nevyhrál nebo nedojde k vyčerpání pokusů nebo nevyprší čas)
            {
                if (herniMod == "3")
                {
                    double uplynulo = (DateTime.Now - casStartu).TotalSeconds;
                    int zbyva = casovyLimitSekund - (int)uplynulo;
                    if (zbyva <= 0)
                    {
                        casVyprsel = true;
                        break;
                    }
                    Console.WriteLine($"[Zbývající čas: {zbyva} s]");
                }

                Console.Write($"Pokus {aktualniPokus + 1}/{maxPokusu}: ");
                // Načte vstup, odstraní mezery, převede na velká písmena a ošetří prázdný vstup
                string tip = Console.ReadLine()?.Trim().ToUpper() ?? ""; 
                if (herniMod == "3" && (DateTime.Now - casStartu).TotalSeconds >= casovyLimitSekund)
                {
                    casVyprsel = true;
                    Console.WriteLine("\nČas vypršel ještě před odesláním slova!");
                    break;
                }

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
                            znamePozice[nahodnyIndex] = tajneSlovo[nahodnyIndex];
                        }
                    continue;
                }
                if (tip.Length != tajneSlovo.Length)
                {
                    Console.WriteLine($"Slovo musí mít přesně {tajneSlovo.Length} písmen!");
                    continue; // Přeskočí zbytek smyčky a pokračuje dalším pokusem
                }
                //  Validace pravidel pro Hard Mode před vyhodnocením pokusu
                if (herniMod == "2")
                {
                    bool poruseniHardModu = false;
                    // 1. Kontrola zelených písmen (musí být na stejné pozici)
                    for (int i = 0; i < tajneSlovo.Length; i++)
                    {
                        if (znamePozice[i] != '\0' && tip[i] != znamePozice[i])
                        {
                            Console.WriteLine($"HARD MODE: Na {i + 1}. pozici musí být písmeno '{znamePozice[i]}'!");
                            poruseniHardModu = true;
                            break;
                        }
                    }
                    // 2. Kontrola žlutých písmen (musí být obsažena kdekoli ve slově)
                    if (!poruseniHardModu)
                    {
                        for (int i = 0; i < zlutaPismena.Length; i++)
                        {
                            if (!tip.Contains(zlutaPismena[i]))
                            {
                                Console.WriteLine($"HARD MODE: Slovo musí obsahovat již odhalené písmeno '{zlutaPismena[i]}'!");
                                poruseniHardModu = true;
                                break;
                            }
                        }
                    }

                    if (poruseniHardModu)
                    {
                        continue; // Pokus se nepočítá, hráč musí zadat slovo znovu
                    }
                }
        
                aktualniPokus++; 
                if (barevnyRezim) // Pokud je nastaven barevný režim
                {   
                    for (int i = 0; i < tip.Length; i++) //Cyklus pro vyhodnocení každého písmena ve slově
                    {
                        if (tip[i] == tajneSlovo[i])
                        {
                            Console.ForegroundColor = ConsoleColor.DarkGreen; //Jestliže je písmeno na správném místě ve slově
                            znamePozice[i] = tip[i]; // Uložení zeleného písmene pro Hard Mode
                        }
                        else if (tajneSlovo.Contains(tip[i])) //.Contains(): Jestliže písmeno je vtajném slově
                        {
                            Console.ForegroundColor = ConsoleColor.DarkYellow;
                            if (!zlutaPismena.Contains(tip[i])) zlutaPismena += tip[i]; // Uložení žlutého písmene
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
                            znamePozice[i] = tip[i];
                        }
                        else if (tajneSlovo.Contains(tip[i])) //.Contains(): Jestliže písmeno je vtajném slově
                        {
                            Console.WriteLine($" {tip[i]} - JINDE");
                            if (!zlutaPismena.Contains(tip[i])) zlutaPismena += tip[i];
                        }
                        else
                        {
                            Console.WriteLine($" {tip[i]} - ŠPATNĚ"); // Jestliže písmeno ve slově vůbec není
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
            else if (casVyprsel)
            {
                Console.WriteLine($"Prohráli jste! Vypršel čas. Tajné slovo bylo: {tajneSlovo}");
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
        Console.WriteLine("Cílem hry je uhodnout tajné slovo (4 až 6 písmen dle výběru) na 6 pokusů.");
        Console.WriteLine();
        Console.WriteLine(" KLASICKÝ MÓD: Standardní pravidla bez dalších omezení.");
        Console.WriteLine(" HARD MODE: Všechna odhalená písmena (zelená i žlutá) musíte použít v dalších tipech.");
        Console.WriteLine(" HRA NA ČAS: Na uhodnutí slova máte časový limit 60 sekund.");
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