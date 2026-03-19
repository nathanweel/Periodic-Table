using System;
using System.Collections.Generic;
using System.Linq;

static class Globals
{
    public static string Periodic_Table = "|   1   2   3   4   5   6   7   8   9   10  11  12  13  14  15  16  17  18 |\r\n|                                                                          |\r\n|1  H                                                                   He |\r\n|                                                                          |\r\n|2  Li  Be                                          B   C   N   O   F   Ne |\r\n|                                                                          |\r\n|3  Na  Mg                                          Al  Si  P   S   Cl  Ar |\r\n|                                                                          |\r\n|4  K   Ca  Sc  Ti  V   Cr  Mn  Fe  Co  Ni  Cu  Zn  Ga  Ge  As  Se  Br  Kr |\r\n|                                                                          |\r\n|5  Rb  Sr  Y   Zr  Nb  Mo  Tc  Ru  Rh  Pd  Ag  Cd  In  Sn  Sb  Te  I   Xe |\r\n|                                                                          |\r\n|6  Cs  Ba  *   Hf  Ta  W   Re  Os  Ir  Pt  Au  Hg  Tl  Pb  Bi  Po  At  Rn |\r\n|                                                                          |\r\n|7  Fr  Ra  **  Rf  Db  Sg  Bh  Hs  Mt  Ds  Rg  Cn  Nh  Fl  Mc  Lv  Ts  Og |\r\n|__________________________________________________________________________|\r\n|                                                                          |\r\n|                                                                          |\r\n| Lanthanide*   La  Ce  Pr  Nd  Pm  Sm  Eu  Gd  Tb  Dy  Ho  Er  Tm  Yb  Lu |\r\n|                                                                          |\r\n|  Actinide**   Ac  Th  Pa  U   Np  Pu  Am  Cm  Bk  Cf  Es  Fm  Md  No  Lr |\r\n|__________________________________________________________________________|\r";
    public static string Ascii_Title = " ________  _______   ________  ___  ________  ________  ___  ________     \r\n|\\   __  \\|\\  ___ \\ |\\   __  \\|\\  \\|\\   __  \\|\\   ___ \\|\\  \\|\\   ____\\    \r\n\\ \\  \\|\\  \\ \\   __/|\\ \\  \\|\\  \\ \\  \\ \\  \\|\\  \\ \\  \\_|\\ \\ \\  \\ \\  \\___|    \r\n \\ \\   ____\\ \\  \\_|/_\\ \\   _  _\\ \\  \\ \\  \\\\\\  \\ \\  \\ \\\\ \\ \\  \\ \\  \\       \r\n  \\ \\  \\___|\\ \\  \\_|\\ \\ \\  \\\\  \\\\ \\  \\ \\  \\\\\\  \\ \\  \\_\\\\ \\ \\  \\ \\  \\____  \r\n   \\ \\__\\    \\ \\_______\\ \\__\\\\ _\\\\ \\__\\ \\_______\\ \\_______\\ \\__\\ \\_______\\\r\n    \\|__|     \\|_______|\\|__|\\|__|\\|__|\\|_______|\\|_______|\\|__|\\|_______|\r\n                                                                          \r\n                                                                          \r\n                                                                          \r\n _________  ________  ________  ___       _______                         \r\n|\\___   ___\\\\   __  \\|\\   __  \\|\\  \\     |\\  ___ \\                        \r\n\\|___ \\  \\_\\ \\  \\|\\  \\ \\  \\|\\ /\\ \\  \\    \\ \\   __/|                       \r\n     \\ \\  \\ \\ \\   __  \\ \\   __  \\ \\  \\    \\ \\  \\_|/__                     \r\n      \\ \\  \\ \\ \\  \\ \\  \\ \\  \\|\\  \\ \\  \\____\\ \\  \\_|\\ \\                    \r\n       \\ \\__\\ \\ \\__\\ \\__\\ \\_______\\ \\_______\\ \\_______\\                   \r\n        \\|__|  \\|__|\\|__|\\|_______|\\|_______|\\|_______|                   ";
}

public class Element
{
    required public string Name { get; set; }
    required public string Symbol { get; set; }
    public int AtomicNumber { get; set; }
    public double AtomicMass { get; set; }
    required public string Group { get; set; } // e.g., "Alkali Metal", "Halogen", "Noble Gas"
    // Add other relevant properties as needed (e.g., electron configuration, melting point, boiling point)

    public override string ToString()
    {
        return $"Name: {Name}, Symbol: {Symbol}, Atomic Number: {AtomicNumber}, Average Atomic Mass: {AtomicMass}, Group: {Group}";
    }
}

public class PeriodicTable
{
    private List<Element> elements;

    public PeriodicTable()
    {   
        elements = new List<Element>()
        {   
            // The 118 elements of the Periodic Table!
            new Element { Name = "Hydrogen", Symbol = "H", AtomicNumber = 1, AtomicMass = 1.008, Group = "Nonmetal" },
            new Element { Name = "Helium", Symbol = "He", AtomicNumber = 2, AtomicMass = 4.002602, Group = "Noble Gas" },
            new Element { Name = "Lithium", Symbol = "Li", AtomicNumber = 3, AtomicMass = 6.94, Group = "Alkali Metal" },
            new Element { Name = "Beryllium", Symbol = "Be", AtomicNumber = 4, AtomicMass = 9.0121831, Group = "Alkaline Earth Metal" },
            new Element { Name = "Boron", Symbol = "B", AtomicNumber = 5, AtomicMass = 10.81, Group = "Metalloid" },
            new Element { Name = "Carbon", Symbol = "C", AtomicNumber = 6, AtomicMass = 12.011, Group = "Nonmetal" },
            new Element { Name = "Nitrogen", Symbol = "N", AtomicNumber = 7, AtomicMass = 14.007, Group = "Nonmetal" },
            new Element { Name = "Oxygen", Symbol = "O", AtomicNumber = 8, AtomicMass = 15.999, Group = "Nonmetal" },
            new Element { Name = "Fluorine", Symbol = "F", AtomicNumber = 9, AtomicMass = 18.998403163, Group = "Halogen" },
            new Element { Name = "Neon", Symbol = "Ne", AtomicNumber = 10, AtomicMass = 20.1797, Group = "Noble Gas" },
            new Element { Name = "Sodium", Symbol = "Na", AtomicNumber = 11, AtomicMass = 22.98976928, Group = "Alkali Metal" },
            new Element { Name = "Magnesium", Symbol = "Mg", AtomicNumber = 12, AtomicMass = 24.305, Group = "Alkaline Earth Metal" },
            new Element { Name = "Aluminum", Symbol = "Al", AtomicNumber = 13, AtomicMass = 26.9815385, Group = "Post-transition Metal" },
            new Element { Name = "Silicon", Symbol = "Si", AtomicNumber = 14, AtomicMass = 28.085, Group = "Metalloid" },
            new Element { Name = "Phosphorus", Symbol = "P", AtomicNumber = 15, AtomicMass = 30.973761998, Group = "Nonmetal" },
            new Element { Name = "Sulfur", Symbol = "S", AtomicNumber = 16, AtomicMass = 32.06, Group = "Nonmetal" },
            new Element { Name = "Chlorine", Symbol = "Cl", AtomicNumber = 17, AtomicMass = 35.45, Group = "Halogen" },
            new Element { Name = "Argon", Symbol = "Ar", AtomicNumber = 18, AtomicMass = 39.948, Group = "Noble Gas" },
            new Element { Name = "Potassium", Symbol = "K", AtomicNumber = 19, AtomicMass = 39.0983, Group = "Alkali Metal" },
            new Element { Name = "Calcium", Symbol = "Ca", AtomicNumber = 20, AtomicMass = 40.078, Group = "Alkaline Earth Metal" },
            new Element { Name = "Scandium", Symbol = "Sc", AtomicNumber = 21, AtomicMass = 44.955908, Group = "Transition Metal" },
            new Element { Name = "Titanium", Symbol = "Ti", AtomicNumber = 22, AtomicMass = 47.867, Group = "Transition Metal" },
            new Element { Name = "Vanadium", Symbol = "V", AtomicNumber = 23, AtomicMass = 50.9415, Group = "Transition Metal" },
            new Element { Name = "Chromium", Symbol = "Cr", AtomicNumber = 24, AtomicMass = 51.9961, Group = "Transition Metal" },
            new Element { Name = "Manganese", Symbol = "Mn", AtomicNumber = 25, AtomicMass = 54.938043, Group = "Transition Metal" },
            new Element { Name = "Iron", Symbol = "Fe", AtomicNumber = 26, AtomicMass = 55.845, Group = "Transition Metal" },
            new Element { Name = "Cobalt", Symbol = "Co", AtomicNumber = 27, AtomicMass = 58.933194, Group = "Transition Metal" },
            new Element { Name = "Nickel", Symbol = "Ni", AtomicNumber = 28, AtomicMass = 58.6934, Group = "Transition Metal" },
            new Element { Name = "Copper", Symbol = "Cu", AtomicNumber = 29, AtomicMass = 63.546, Group = "Transition Metal" },
            new Element { Name = "Zinc", Symbol = "Zn", AtomicNumber = 30, AtomicMass = 65.38, Group = "Transition Metal" },
            new Element { Name = "Gallium", Symbol = "Ga", AtomicNumber = 31, AtomicMass = 69.723, Group = "Post-transition Metal" },
            new Element { Name = "Germanium", Symbol = "Ge", AtomicNumber = 32, AtomicMass = 72.63, Group = "Metalloid" },
            new Element { Name = "Arsenic", Symbol = "As", AtomicNumber = 33, AtomicMass = 74.921595, Group = "Metalloid" },
            new Element { Name = "Selenium", Symbol = "Se", AtomicNumber = 34, AtomicMass = 78.971, Group = "Nonmetal" },
            new Element { Name = "Bromine", Symbol = "Br", AtomicNumber = 35, AtomicMass = 79.904, Group = "Halogen" },
            new Element { Name = "Krypton", Symbol = "Kr", AtomicNumber = 36, AtomicMass = 83.798, Group = "Noble Gas" },
            new Element { Name = "Rubidium", Symbol = "Rb", AtomicNumber = 37, AtomicMass = 85.4678, Group = "Alkali Metal" },
            new Element { Name = "Strontium", Symbol = "Sr", AtomicNumber = 38, AtomicMass = 87.62, Group = "Alkaline Earth Metal" },
            new Element { Name = "Yttrium", Symbol = "Y", AtomicNumber = 39, AtomicMass = 88.90584, Group = "Transition Metal" },
            new Element { Name = "Zirconium", Symbol = "Zr", AtomicNumber = 40, AtomicMass = 91.224, Group = "Transition Metal" },
            new Element { Name = "Niobium", Symbol = "Nb", AtomicNumber = 41, AtomicMass = 92.90637, Group = "Transition Metal" },
            new Element { Name = "Molybdenum", Symbol = "Mo", AtomicNumber = 42, AtomicMass = 95.96, Group = "Transition Metal" },
            new Element { Name = "Technetium", Symbol = "Tc", AtomicNumber = 43, AtomicMass = 98, Group = "Transition Metal" },
            new Element { Name = "Ruthenium", Symbol = "Ru", AtomicNumber = 44, AtomicMass = 101.07, Group = "Transition Metal" },
            new Element { Name = "Rhodium", Symbol = "Rh", AtomicNumber = 45, AtomicMass = 102.90550, Group = "Transition Metal" },
            new Element { Name = "Palladium", Symbol = "Pd", AtomicNumber = 46, AtomicMass = 106.42, Group = "Transition Metal" },
            new Element { Name = "Silver", Symbol = "Ag", AtomicNumber = 47, AtomicMass = 107.8682, Group = "Transition Metal" },
            new Element { Name = "Cadmium", Symbol = "Cd", AtomicNumber = 48, AtomicMass = 112.414, Group = "Transition Metal" },
            new Element { Name = "Indium", Symbol = "In", AtomicNumber = 49, AtomicMass = 114.818, Group = "Post-transition Metal" },
            new Element { Name = "Tin", Symbol = "Sn", AtomicNumber = 50, AtomicMass = 118.710, Group = "Post-transition Metal" },
            new Element { Name = "Antimony", Symbol = "Sb", AtomicNumber = 51, AtomicMass = 121.760, Group = "Metalloid" },
            new Element { Name = "Tellurium", Symbol = "Te", AtomicNumber = 52, AtomicMass = 127.60, Group = "Metalloid" },
            new Element { Name = "Iodine", Symbol = "I", AtomicNumber = 53, AtomicMass = 126.90447, Group = "Halogen" },
            new Element { Name = "Xenon", Symbol = "Xe", AtomicNumber = 54, AtomicMass = 131.293, Group = "Noble Gas" },
            new Element { Name = "Cesium", Symbol = "Cs", AtomicNumber = 55, AtomicMass = 132.90545196, Group = "Alkali Metal" },
            new Element { Name = "Barium", Symbol = "Ba", AtomicNumber = 56, AtomicMass = 137.327, Group = "Alkaline Earth Metal" },
            new Element { Name = "Lanthanum", Symbol = "La", AtomicNumber = 57, AtomicMass = 138.90547, Group = "Lanthanide" },
            new Element { Name = "Cerium", Symbol = "Ce", AtomicNumber = 58, AtomicMass = 140.116, Group = "Lanthanide" },
            new Element { Name = "Praseodymium", Symbol = "Pr", AtomicNumber = 59, AtomicMass = 140.90766, Group = "Lanthanide" },
            new Element { Name = "Neodymium", Symbol = "Nd", AtomicNumber = 60, AtomicMass = 144.242, Group = "Lanthanide" },
            new Element { Name = "Promethium", Symbol = "Pm", AtomicNumber = 61, AtomicMass = 145, Group = "Lanthanide" },
            new Element { Name = "Samarium", Symbol = "Sm", AtomicNumber = 62, AtomicMass = 150.36, Group = "Lanthanide" },
            new Element { Name = "Europium", Symbol = "Eu", AtomicNumber = 63, AtomicMass = 151.964, Group = "Lanthanide" },
            new Element { Name = "Gadolinium", Symbol = "Gd", AtomicNumber = 64, AtomicMass = 157.25, Group = "Lanthanide" },
            new Element { Name = "Terbium", Symbol = "Tb", AtomicNumber = 65, AtomicMass = 158.92535, Group = "Lanthanide" },
            new Element { Name = "Dysprosium", Symbol = "Dy", AtomicNumber = 66, AtomicMass = 162.500, Group = "Lanthanide" },
            new Element { Name = "Holmium", Symbol = "Ho", AtomicNumber = 67, AtomicMass = 164.93033, Group = "Lanthanide" },
            new Element { Name = "Erbium", Symbol = "Er", AtomicNumber = 68, AtomicMass = 167.259, Group = "Lanthanide" },
            new Element { Name = "Thulium", Symbol = "Tm", AtomicNumber = 69, AtomicMass = 168.93422, Group = "Lanthanide" },
            new Element { Name = "Ytterbium", Symbol = "Yb", AtomicNumber = 70, AtomicMass = 173.045, Group = "Lanthanide" },
            new Element { Name = "Lutetium", Symbol = "Lu", AtomicNumber = 71, AtomicMass = 174.9668, Group = "Lanthanide" },
            new Element { Name = "Hafnium", Symbol = "Hf", AtomicNumber = 72, AtomicMass = 178.49, Group = "Transition Metal" },
            new Element { Name = "Tantalum", Symbol = "Ta", AtomicNumber = 73, AtomicMass = 180.94788, Group = "Transition Metal" },
            new Element { Name = "Tungsten", Symbol = "W", AtomicNumber = 74, AtomicMass = 183.84, Group = "Transition Metal" },
            new Element { Name = "Rhenium", Symbol = "Re", AtomicNumber = 75, AtomicMass = 186.207, Group = "Transition Metal" },
            new Element { Name = "Osmium", Symbol = "Os", AtomicNumber = 76, AtomicMass = 190.23, Group = "Transition Metal" },
            new Element { Name = "Iridium", Symbol = "Ir", AtomicNumber = 77, AtomicMass = 192.217, Group = "Transition Metal" },
            new Element { Name = "Platinum", Symbol = "Pt", AtomicNumber = 78, AtomicMass = 195.084, Group = "Transition Metal" },
            new Element { Name = "Gold", Symbol = "Au", AtomicNumber = 79, AtomicMass = 196.966569, Group = "Transition Metal" },
            new Element { Name = "Mercury", Symbol = "Hg", AtomicNumber = 80, AtomicMass = 200.592, Group = "Transition Metal" },
            new Element { Name = "Thallium", Symbol = "Tl", AtomicNumber = 81, AtomicMass = 204.3833, Group = "Post-transition Metal" },
            new Element { Name = "Lead", Symbol = "Pb", AtomicNumber = 82, AtomicMass = 207.2, Group = "Post-transition Metal" },
            new Element { Name = "Bismuth", Symbol = "Bi", AtomicNumber = 83, AtomicMass = 208.98040, Group = "Post-transition Metal" },
            new Element { Name = "Polonium", Symbol = "Po", AtomicNumber = 84, AtomicMass = 209, Group = "Metalloid" },
            new Element { Name = "Astatine", Symbol = "At", AtomicNumber = 85, AtomicMass = 210, Group = "Halogen" },
            new Element { Name = "Radon", Symbol = "Rn", AtomicNumber = 86, AtomicMass = 222, Group = "Noble Gas" },
            new Element { Name = "Francium", Symbol = "Fr", AtomicNumber = 87, AtomicMass = 223, Group = "Alkali Metal" },
            new Element { Name = "Radium", Symbol = "Ra", AtomicNumber = 88, AtomicMass = 226, Group = "Alkaline Earth Metal" },
            new Element { Name = "Actinium", Symbol = "Ac", AtomicNumber = 89, AtomicMass = 227, Group = "Actinide" },
            new Element { Name = "Thorium", Symbol = "Th", AtomicNumber = 90, AtomicMass = 232.0377, Group = "Actinide" },
            new Element { Name = "Protactinium", Symbol = "Pa", AtomicNumber = 91, AtomicMass = 231.03588, Group = "Actinide" },
            new Element { Name = "Uranium", Symbol = "U", AtomicNumber = 92, AtomicMass = 238.02891, Group = "Actinide" },
            new Element { Name = "Neptunium", Symbol = "Np", AtomicNumber = 93, AtomicMass = 237, Group = "Actinide" },
            new Element { Name = "Plutonium", Symbol = "Pu", AtomicNumber = 94, AtomicMass = 244, Group = "Actinide" },
            new Element { Name = "Americium", Symbol = "Am", AtomicNumber = 95, AtomicMass = 243, Group = "Actinide" },
            new Element { Name = "Curium", Symbol = "Cm", AtomicNumber = 96, AtomicMass = 247, Group = "Actinide" },
            new Element { Name = "Berkelium", Symbol = "Bk", AtomicNumber = 97, AtomicMass = 247, Group = "Actinide" },
            new Element { Name = "Californium", Symbol = "Cf", AtomicNumber = 98, AtomicMass = 251, Group = "Actinide" },
            new Element { Name = "Einsteinium", Symbol = "Es", AtomicNumber = 99, AtomicMass = 252, Group = "Actinide" },
            new Element { Name = "Fermium", Symbol = "Fm", AtomicNumber = 100, AtomicMass = 257, Group = "Actinide" },
            new Element { Name = "Mendelevium", Symbol = "Md", AtomicNumber = 101, AtomicMass = 258, Group = "Actinide" },
            new Element { Name = "Nobelium", Symbol = "No", AtomicNumber = 102, AtomicMass = 259, Group = "Actinide" },
            new Element { Name = "Lawrencium", Symbol = "Lr", AtomicNumber = 103, AtomicMass = 262, Group = "Actinide" },
            new Element { Name = "Rutherfordium", Symbol = "Rf", AtomicNumber = 104, AtomicMass = 267, Group = "Transition Metal" },
            new Element { Name = "Dubnium", Symbol = "Db", AtomicNumber = 105, AtomicMass = 268, Group = "Transition Metal" },
            new Element { Name = "Seaborgium", Symbol = "Sg", AtomicNumber = 106, AtomicMass = 271, Group = "Transition Metal" },
            new Element { Name = "Bohrium", Symbol = "Bh", AtomicNumber = 107, AtomicMass = 272, Group = "Transition Metal" },
            new Element { Name = "Hassium", Symbol = "Hs", AtomicNumber = 108, AtomicMass = 270, Group = "Transition Metal" },
            new Element { Name = "Meitnerium", Symbol = "Mt", AtomicNumber = 109, AtomicMass = 278, Group = "Transition Metal" },
            new Element { Name = "Darmstadtium", Symbol = "Ds", AtomicNumber = 110, AtomicMass = 281, Group = "Transition Metal" },
            new Element { Name = "Roentgenium", Symbol = "Rg", AtomicNumber = 111, AtomicMass = 282, Group = "Transition Metal" },
            new Element { Name = "Copernicium", Symbol = "Cn", AtomicNumber = 112, AtomicMass = 285, Group = "Transition Metal" },
            new Element { Name = "Nihonium", Symbol = "Nh", AtomicNumber = 113, AtomicMass = 286, Group = "Post-transition Metal" },
            new Element { Name = "Flerovium", Symbol = "Fl", AtomicNumber = 114, AtomicMass = 289, Group = "Post-transition Metal" },
            new Element { Name = "Moscovium", Symbol = "Mc", AtomicNumber = 115, AtomicMass = 290, Group = "Post-transition Metal" },
            new Element { Name = "Livermorium", Symbol = "Lv", AtomicNumber = 116, AtomicMass = 293, Group = "Post-transition Metal" },
            new Element { Name = "Tennessine", Symbol = "Ts", AtomicNumber = 117, AtomicMass = 294, Group = "Halogen" },
            new Element { Name = "Oganesson", Symbol = "Og", AtomicNumber = 118, AtomicMass = 294, Group = "Noble Gas" }
        };
    }

    public Element GetElement(string query)
    {
        // Search by name, symbol, or atomic number (you can expand this)
#pragma warning disable CS8603 // Possible null reference return.
        return elements.FirstOrDefault(e =>
            e.Name.Equals(query, StringComparison.OrdinalIgnoreCase) ||
            e.Symbol.Equals(query, StringComparison.OrdinalIgnoreCase) ||
            e.AtomicNumber.ToString() == query);
#pragma warning restore CS8603 // Possible null reference return.
    }

    public void GiveElement(PeriodicTable table)
    {   
        Console.ForegroundColor = ConsoleColor.DarkGreen;
        Console.WriteLine(Globals.Periodic_Table);

        Console.ForegroundColor= ConsoleColor.White;
        Console.WriteLine("\nEnter the name, symbol, or atomic number of an element: ");
        string input = Console.ReadLine();

        Element foundElement = table.GetElement(input);

        if (foundElement != null)
        {
            Console.Clear(); // Clear the previous prompt and any prior results

            Console.WriteLine("\nElement Found:");

            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine(foundElement);
        }
        else
        {
            Console.WriteLine("\nElement not found.");
        }
    }
}

public class Program
{
    public static void Main(string[] args)
    {
        bool repeat = true;

        Console.ForegroundColor = ConsoleColor.DarkGreen;
        Console.WriteLine(Globals.Ascii_Title);

        PeriodicTable table = new();

        do
        {   
            Console.ForegroundColor= ConsoleColor.White;
            Console.WriteLine("\nPress any key to continue...\n");
            Console.ReadKey(); // Wait for user input

            table.GiveElement(table);
        }
        while (repeat);

        
    }
}

// β−
// α