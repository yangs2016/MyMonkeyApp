namespace MyMonkeyApp;

/// <summary>
/// Provides static methods and data for managing monkey species information.
/// </summary>
public static class MonkeyHelper
{
    private static readonly List<Monkey> monkeys =
    [
        new Monkey
        {
            Name = "Baboon",
            Location = "Africa & Asia",
            Description = "Baboons are African and Asian members of the genus Papio, part of the subfamily Cercopithecinae.",
            Population = 10000,
            Image = "https://upload.wikimedia.org/wikipedia/commons/thumb/9/96/Portrait_Of_A_Baboon.jpg/314px-Portrait_Of_A_Baboon.jpg",
            Latitude = -8.783195,
            Longitude = 34.508523
        },
        new Monkey
        {
            Name = "Capuchin Monkey",
            Location = "Central & South America",
            Description = "The capuchin monkeys are New World monkeys of the subfamily Cebinae. They are readily identified as the 'organ grinder' monkey.",
            Population = 23000,
            Image = "https://upload.wikimedia.org/wikipedia/commons/thumb/4/40/Capuchin_Costa_Rica.jpg/320px-Capuchin_Costa_Rica.jpg",
            Latitude = 12.769013,
            Longitude = -85.602364
        },
        new Monkey
        {
            Name = "Blue Monkey",
            Location = "Central and East Africa",
            Description = "The blue monkey or diademed monkey is a species of Old World monkey native to Central and East Africa, ranging from the upper Congo River basin east to the East African Rift and south to northern Angola and Zambia.",
            Population = 12000,
            Image = "https://upload.wikimedia.org/wikipedia/commons/thumb/8/83/BlueMonkey.jpg/320px-BlueMonkey.jpg",
            Latitude = -8.783195,
            Longitude = 34.508523
        },
        new Monkey
        {
            Name = "Squirrel Monkey",
            Location = "Central & South America",
            Description = "The squirrel monkeys are the New World monkeys of the genus Saimiri. They are the only genus in the subfamily Saimirinae. The name of the genus Saimiri is of Tupi origin.",
            Population = 270000,
            Image = "https://upload.wikimedia.org/wikipedia/commons/thumb/2/20/Saimiri_sciureus-1_Luc_Viatour.jpg/320px-Saimiri_sciureus-1_Luc_Viatour.jpg",
            Latitude = -8.783195,
            Longitude = -55.491477
        },
        new Monkey
        {
            Name = "Golden Lion Tamarin",
            Location = "Brazil",
            Description = "The golden lion tamarin also known as the golden marmoset, is a small New World monkey of the family Callitrichidae.",
            Population = 3200,
            Image = "https://upload.wikimedia.org/wikipedia/commons/thumb/8/87/Golden_lion_tamarin_portrait3.jpg/320px-Golden_lion_tamarin_portrait3.jpg",
            Latitude = -14.235004,
            Longitude = -51.925280
        },
        new Monkey
        {
            Name = "Howler Monkey",
            Location = "South America",
            Description = "Howler monkeys are among the largest of the New World monkeys. Fifteen species are currently recognised. Previously classified in the family Cebidae, they are now placed in the family Atelidae.",
            Population = 50000,
            Image = "https://upload.wikimedia.org/wikipedia/commons/thumb/0/0d/Alouatta_guariba.jpg/320px-Alouatta_guariba.jpg",
            Latitude = -8.783195,
            Longitude = -55.491477
        },
        new Monkey
        {
            Name = "Japanese Macaque",
            Location = "Japan",
            Description = "The Japanese macaque, is a terrestrial Old World monkey species native to Japan. They are also sometimes known as the snow monkey.",
            Population = 114431,
            Image = "https://upload.wikimedia.org/wikipedia/commons/thumb/c/c1/Macaca_fuscata_fuscata1.jpg/320px-Macaca_fuscata_fuscata1.jpg",
            Latitude = 36.204824,
            Longitude = 138.252924
        },
        new Monkey
        {
            Name = "Mandrill",
            Location = "Africa",
            Description = "The mandrill is a primate of the Old World monkey family, closely related to the baboons and even more closely to the drill. It is found in southern Cameroon, Gabon, Equatorial Guinea, and Congo.",
            Population = 17000,
            Image = "https://upload.wikimedia.org/wikipedia/commons/thumb/7/75/Mandrill_at_san_francisco_zoo.jpg/320px-Mandrill_at_san_francisco_zoo.jpg",
            Latitude = -0.228021,
            Longitude = 15.827659
        },
        new Monkey
        {
            Name = "Proboscis Monkey",
            Location = "Borneo",
            Description = "The proboscis monkey or long-nosed monkey, known as the bekantan in Malay, is a reddish-brown arboreal Old World monkey with an unusually large nose.",
            Population = 15000,
            Image = "https://upload.wikimedia.org/wikipedia/commons/thumb/e/e5/Proboscis_Monkey_in_Borneo.jpg/320px-Proboscis_Monkey_in_Borneo.jpg",
            Latitude = 1.5535129,
            Longitude = 110.3592252
        },
        new Monkey
        {
            Name = "Red-shanked Douc",
            Location = "Asia",
            Description = "The red-shanked douc is a species of Old World monkey, among the most colourful of all primates. The douc is an arboreal and diurnal monkey.",
            Population = 1000,
            Image = "https://upload.wikimedia.org/wikipedia/commons/thumb/9/9f/Portrait_of_a_Douc.jpg/159px-Portrait_of_a_Douc.jpg",
            Latitude = 16.111648,
            Longitude = 108.262122
        }
    ];

    /// <summary>
    /// Gets the full list of monkey species.
    /// </summary>
    /// <returns>A read-only list of all <see cref="Monkey"/> objects.</returns>
    public static IReadOnlyList<Monkey> GetMonkeys() => monkeys.AsReadOnly();

    /// <summary>
    /// Finds a monkey by its name (case-insensitive).
    /// </summary>
    /// <param name="name">The name of the monkey species to search for.</param>
    /// <returns>The matching <see cref="Monkey"/>, or <c>null</c> if not found.</returns>
    public static Monkey? GetMonkeyByName(string name) =>
        monkeys.FirstOrDefault(m => m.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

    /// <summary>
    /// Returns a randomly selected monkey from the list.
    /// </summary>
    /// <returns>A randomly chosen <see cref="Monkey"/>.</returns>
    public static Monkey GetRandomMonkey() =>
        monkeys[Random.Shared.Next(monkeys.Count)];
}
