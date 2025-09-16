// --- VARIABELEN ---
string name = "";
int age = 0;
string postcode = "";
string gemeente = "";
string straat = "";
string huisnummer = "";

string adres2 = straat + " " + huisnummer + ", " + postcode + " " + gemeente;
string hobby1 = "";
string hobby2 = "";
bool hasPEt = false;
// --- INPUT opvragen ---
Console.Write("Wat is uw naam?: ");
name = Console.ReadLine();
Console.Write("Wat is uw leeftijd?: ");
age = Convert.ToInt32(Console.ReadLine());
Console.Write("Op welke straat woon je?: ");
straat = Console.ReadLine();
Console.Write("Wat is je huisnummer?: ");
huisnummer = Console.ReadLine();
Console.Write("Wat is je postcode?: ");
postcode = Console.ReadLine();
Console.Write("In welke gemeente woon je?: ");
gemeente = Console.ReadLine();
Console.Write("Wat is je eerste hobby?: ");
hobby1 = Console.ReadLine();
Console.Write("Wat is je tweede hobby?: ");
hobby2 = Console.ReadLine();
Console.Write("Heb je een huisdier (true/false)?: ");
hasPEt = Convert.ToBoolean(Console.ReadLine());

string adres = $"{straat} {huisnummer}, {postcode} {gemeente}";

// leegmaken van de console
Console.BackgroundColor = ConsoleColor.Magenta;
Console.ForegroundColor = ConsoleColor.White;
Console.Clear();
// --- OUTPUT geven --- //

Console.WriteLine("################################################################");
Console.WriteLine("#\tJe naam is: " + name);
Console.WriteLine("#\tJe leeftijd is: " + age);
Console.WriteLine("#\tJe adres is: " + adres);
Console.WriteLine("#\tUw hobby's zijn " + hobby1 + " en " + hobby2);
Console.WriteLine("#\tEn je hebt een huisdier: " + hasPEt);
Console.WriteLine("###############################################################");