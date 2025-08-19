namespace Vehicles
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<IDriveable> list =
                [
                new Motorcycle("Ducati"),
                new Car("Toyota")
                ];

            foreach (IDriveable v in list)
            {
                Console.WriteLine(v.Start());
                Console.WriteLine(v.Stop());
            }
        }
    }
}
