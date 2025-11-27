namespace zadanie3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int liczba = 0;

            if (liczba > 0)

            {

                Console.WriteLine("Liczba dodatnia");

            }

            else

            {

                Console.WriteLine("Liczba ujemna");

            }

            int liczba2 = 0;

            if (liczba2 > 0)

            {

                Console.WriteLine("Liczba dodatnia");

            }

            else if (liczba2 < 0)

            {

                Console.WriteLine("Liczba ujemna");

            }
            else if (liczba2 == 0) 
            {
                Console.WriteLine("Liczba jest równa 0");
            }
            // liczba 0 nie jest ani dodatnia ani ujemna
        }
    }
}
