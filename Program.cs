public class Program
{
    public static void Main()
    {
        Hero[] heroes = new Hero[5];
        heroes[0] = new Hero("Ozgur", 100, 15);
        heroes[1] = new Hero("Kayra", 80, 17);
        heroes[2] = new Hero("Ilhan", 120, 12);
        heroes[3] = new Hero("Mami", 90, 16);
        heroes[4] = new Hero("Mahmud", 110, 13);

        heroes[2].power = 13;

        bool running = true;

        while (running)
        {
            Console.WriteLine();
            Console.WriteLine("1) List 2) Duel 3) Heal 4) Champion 0) Exit");
            Console.Write("> ");
            string input = Console.ReadLine();

            if (!int.TryParse(input, out int choice))
            {
                Console.WriteLine("Please enter a number.");
                continue;
            }

            switch (choice)
            {
                case 1:
                    ListAll(heroes);
                    break;

                case 2:
                    Duel(heroes);
                    break;

                case 3:
                    for (int i = 0; i < heroes.Length; i++)
                    {
                        heroes[i].Heal();
                    }
                    Console.WriteLine("All heroes are healed!");
                    break;

                case 4:
                    ShowChampion(heroes);
                    break;

                case 0:
                    running = false;
                    Console.WriteLine("Bye!");
                    break;

                default:
                    Console.WriteLine("Invalid choice.");
                    break;
            }
        }
    }

    static void ListAll(Hero[] list)
    {
        for (int i = 0; i < list.Length; i++)
        {
            Console.Write($"{i}) ");
            list[i].ShowInfo();
        }
    }

    static int AskIndex(string message, int max)
    {
        while (true)
        {
            Console.Write(message);
            if (int.TryParse(Console.ReadLine(), out int index) && index >= 0 && index < max)
            {
                return index;
            }
            Console.WriteLine($"Enter a number between 0 and {max - 1}.");
        }
    }

    static void Duel(Hero[] list)
    {
        int a = AskIndex($"Hero 1 (0-{list.Length - 1})? ", list.Length);
        int b = AskIndex("Hero 2? ", list.Length);

        if (a == b)
        {
            Console.WriteLine("A hero cannot fight itself!");
            return;
        }

        Hero first = list[a];
        Hero second = list[b];

        if (!first.IsAlive() || !second.IsAlive())
        {
            Console.WriteLine("One of the heroes is down. Heal first (option 3).");
            return;
        }

        // They hit each other until one is down
        while (first.IsAlive() && second.IsAlive())
        {
            first.Attack(second);
            if (!second.IsAlive()) break;
            second.Attack(first);
        }

        Hero winner = first.IsAlive() ? first : second;
        winner.wins++;
        Console.WriteLine($"WIN: {winner.name} wins! (wins: {winner.wins})");
    }

    static void ShowChampion(Hero[] list)
    {
        Hero best = list[0];
        for (int i = 1; i < list.Length; i++)
        {
            if (list[i].wins > best.wins)
            {
                best = list[i];
            }
        }

        if (best.wins == 0)
            Console.WriteLine("No duels yet. No champion!");
        else
            Console.WriteLine($"Champion: {best.name} with {best.wins} wins!");
    }
}
