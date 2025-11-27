namespace zadanie7
{
    internal class Program
    {
        static void Main(string[] args)
        {

            string rzymska2 = "MDXIV";

            Dictionary<char, int> wartosci2 = new Dictionary<char, int>

{

  {'I', 1}, {'V', 5}, {'X', 10}, {'L', 50}, {'C', 100}, {'D', 500}, {'M', 1000}

};

            int wynik2 = 0;

            for (int i = 0; i < rzymska2.Length; i++)

            {

                if (i < rzymska2.Length - 1 &&

                  wartosci2[rzymska2[i]] < wartosci2[rzymska2[i + 1]])

                {

                    wynik2 -= wartosci2[rzymska2[i]];

                }

                else

                {

                    wynik2 += wartosci2[rzymska2[i]];

                }

            }

            Console.WriteLine($"Wynik: {wynik2}");
        }
        // brakowało D i M i interpretacji
    }
}