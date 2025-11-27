namespace zadanie1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int dlugosc = 10;

            int szerokosc = 5;

            int obwod = dlugosc + szerokosc;

            Console.WriteLine($"Obwód: {obwod}");


            int dlugosc2 = 10;

            int szerokosc2 = 5;

            int obwod2 = dlugosc2*2 + szerokosc2*2;
            // aby obliczyć obwód trzeba dodać dwie długości i dwie szerokości
            Console.WriteLine($"Obwód: {obwod2}");

        }
    }
}
