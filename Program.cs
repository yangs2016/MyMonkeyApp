using MyMonkeyApp;

PrintBanner();

bool running = true;
while (running)
{
    Console.WriteLine();
    Console.WriteLine("========== 🐒 Monkey Console App ==========");
    Console.WriteLine("1. List all monkeys");
    Console.WriteLine("2. Get details for a specific monkey");
    Console.WriteLine("3. Pick a random monkey");
    Console.WriteLine("4. Exit");
    Console.Write("Select an option: ");

    var input = Console.ReadLine()?.Trim();

    switch (input)
    {
        case "1":
            ListAllMonkeys();
            break;
        case "2":
            GetMonkeyByName();
            break;
        case "3":
            PickRandomMonkey();
            break;
        case "4":
            running = false;
            Console.WriteLine("Goodbye! 🐒");
            break;
        default:
            Console.WriteLine("Invalid option. Please choose 1-4.");
            break;
    }
}

static void PrintBanner()
{
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine(@"
   .--.
  (    )
   \  /  Welcome to the
  (    )   Monkey Console App!
 __\  /__
(  ____  )
 '------'
");
    Console.ResetColor();
}

static void PrintMonkeyDetails(Monkey monkey)
{
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine($"  Name:        {monkey.Name}");
    Console.ResetColor();
    Console.WriteLine($"  Location:    {monkey.Location}");
    Console.WriteLine($"  Population:  {monkey.Population:N0}");
    Console.WriteLine($"  Description: {monkey.Description}");
    Console.WriteLine($"  Coordinates: ({monkey.Latitude}, {monkey.Longitude})");
    Console.WriteLine($"  Image:       {monkey.Image}");
}

static void ListAllMonkeys()
{
    var monkeys = MonkeyHelper.GetMonkeys();
    Console.WriteLine();
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine($"--- {monkeys.Count} Monkeys Found ---");
    Console.ResetColor();
    int index = 1;
    foreach (var monkey in monkeys)
    {
        Console.WriteLine($"  {index++,2}. {monkey.Name} ({monkey.Location})");
    }
}

static void GetMonkeyByName()
{
    Console.Write("Enter monkey name: ");
    var name = Console.ReadLine()?.Trim() ?? string.Empty;
    var monkey = MonkeyHelper.GetMonkeyByName(name);
    Console.WriteLine();
    if (monkey is null)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"  No monkey found with name '{name}'.");
        Console.ResetColor();
    }
    else
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("--- Monkey Details ---");
        Console.ResetColor();
        PrintMonkeyDetails(monkey);
    }
}

static void PickRandomMonkey()
{
    var monkey = MonkeyHelper.GetRandomMonkey();
    Console.WriteLine();
    Console.ForegroundColor = ConsoleColor.Magenta;
    Console.WriteLine("--- 🎲 Random Monkey ---");
    Console.ResetColor();
    Console.WriteLine(@"  (\./)
  ( ._.)  <  Your random monkey is...");
    Console.WriteLine();
    PrintMonkeyDetails(monkey);
}
