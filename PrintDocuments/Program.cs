namespace PrintDocuments
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<IPrintable> list =
                [
                new Invoice(),
                new Report(),
                new Letter()
                ];

            foreach (IPrintable item in list)
            {
                Console.WriteLine(item.Print());
            }
        }
    }
}
