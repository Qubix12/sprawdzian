namespace zadanie4
{
    internal class Program
    { 
     static void Main(string[] args)
        {
            double cenaNetto = 1000;

            double vat = 23; // 23% 

            double cenaBrutto = cenaNetto + vat;

            Console.WriteLine($"Cena brutto: {cenaBrutto}");


            double cenaNetto2 = 1000;

            double vat2 = cenaNetto2*0.23; // 23%

            double cenaBrutto2 = cenaNetto2 + vat2;

            Console.WriteLine($"Cena brutto: {cenaBrutto2}");
        }
        // program nie był dopasowany do obliczenia vatu dla każdej ceny
    }
}
