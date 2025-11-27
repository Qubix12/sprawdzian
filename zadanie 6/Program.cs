namespace zadanie6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> lista1 = new List<int> { 1, 2, 3, 4, 5 };

            List<int> lista2 = new List<int> { 1, 2, 3, 4, 5 };

            bool saRowne = lista1 == lista2;

            Console.WriteLine(saRowne ? "Równe" : "Różne");


            List<int> lista3 = new List<int> { 1, 2, 3, 4, 5 };

            List<int> lista4 = new List<int> { 1, 2, 3, 4, 5 };

            bool saRowne2 = lista3.SequenceEqual(lista4);                

            Console.WriteLine(saRowne2 ? "Równe" : "Różne");
        }
        // sposób sprawdzania był błędny
    }
}