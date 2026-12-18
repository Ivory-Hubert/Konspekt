namespace Tutorial {
    internal class Program {
        static void Main(string[] args) {
            //string sõnum = "";
            //Console.WriteLine("Hello, world!");
            //sõnum = Console.ReadLine();
            //Console.WriteLine(sõnum);

            int arv1 = 0;
            int arv2 = 0;

            arv1 = int.Parse(Console.ReadLine());
            arv2 = int.Parse(Console.ReadLine());

            int summa = arv1 + arv2;

            Console.WriteLine("Liitmistehte tulemus on: " + summa);
        }
    }
}
