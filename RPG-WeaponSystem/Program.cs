namespace RPG_WeaponSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<IWeapon> weapons =
                [
                new Sword(),
                new Bow(),
                new Staff()
                ];

            weapons.ForEach(i => Console.WriteLine($"{i.GetType().Name} Durability: {i.Durability}"));

            while (weapons.Count() > 1)
            {
                for (int i = 0; i < weapons.Count(); i++)
                {
                    IWeapon weapon = weapons[i];

                    if (weapon.Durability <= 0)
                    {
                        weapons.Remove(weapon);
                        continue;
                    }

                    Random random = new Random();
                    IWeapon target = weapons[random.Next(weapons.Count)];

                    if (target == weapon)
                    {
                        i--;
                        continue;
                    }

                    Console.WriteLine();
                    Console.WriteLine(weapon.Attack(target));
                }

                Console.WriteLine("\n");
                weapons.ForEach(i => Console.WriteLine($"{i.GetType().Name} Durability: {i.Durability}"));
            }

            Console.WriteLine(weapons.Single().GetType().Name + " wins!!");
        }
    }
}
