namespace AnimalSounds
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<IMakeSound> animals =
                [
                new Dog(),
                new Cat(),
                new Cow()
                ];

            foreach (IMakeSound animal in animals )
            {
                Console.WriteLine(animal.MakeSound());
            }
        }
    }
}
