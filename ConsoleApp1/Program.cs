namespace zadanie2
{
    internal class Program
    {
        static void Main (string[] args)
        {
            string slowo = "zeszyt";

            int licznik = 0;

            foreach (char litera in slowo)

            {

                if (litera == 'a' || litera == 'e' || litera == 'i' ||

                  litera == 'o' || litera == 'u')

                {

                    licznik++;

                }

            }



            Console.WriteLine($"Liczba samogłosek: {licznik}");

            string slowo2 = "zeszyt";

            int licznik2 = 0;

            foreach (char litera2 in slowo2)

            {

                if (litera2 == 'a' || litera2 == 'e' || litera2 == 'i' ||

                  litera2 == 'o' || litera2 == 'u' || litera2 == 'y'
                  || litera2 == 'ą' || litera2 == 'ę' || litera2 == 'ó')
                  // w sprawdzaniu brakowało samogłosek y,ą,ę,ó
                {

                    licznik2++;

                }

            }



            Console.WriteLine($"Liczba samogłosek: {licznik2}");
        }
    }
}
