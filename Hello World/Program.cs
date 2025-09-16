// --- VARIABELEN --- 

string name = "";

int age = ;

string postcode = "";

string gemeente = "";

string straat = "";

string huisnummer = "";

string adres = "${straat} ${huisnummer}, ${postcode} ${gemeente}";

string hobby1 = "";

string hobby2 = "";

bool hasPEt = ;

// --- INPUT opvragen --- 

Console.WriteLine("Wat is uw naam?: ");

name = Console.ReadLine();

Console.WriteLine("Wat is uw leeftijd?: ");

age = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("Op welke straat woon je?: ");

straat = Console.ReadLine();

Console.WriteLine("Wat is je huisnummer?: ");

huisnummer = Console.ReadLine();

Console.WriteLine("Wat is je postcode?: ");

postcode = Console.ReadLine();

Console.WriteLine("In welke gemeente woon je?: ");

gemeente = Console.ReadLine();

Console.WriteLine("Wat is je eerste hobby?: ");

hobby1 = Console.ReadLine();

Console.WriteLine("Wat is je tweede hobby?: ");

hobby2 = Console.ReadLine();

Console.WriteLine("Heb je een huisdier (true/false)?: ");

hasPEt = Convert.ToBoolean(Console.ReadLine());

// --- OUTPUT geven --- // 

Console.WriteLine("Je naam is: " + name);

Console.WriteLine("Je leeftijd is: " + age);

Console.WriteLine("Je adres is: " + adres);

Console.WriteLine("Uw hobby's zijn" + hobby1 + " en " + hobby2);

Console.WriteLine("En je heeft een huisdier (True/False)");