namespace MyMonkeyApp;

/// <summary>
/// Represents a monkey species with its details.
/// </summary>
public class Monkey
{
    /// <summary>Gets or sets the name of the monkey species.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the geographic location where the monkey is found.</summary>
    public string Location { get; set; } = string.Empty;

    /// <summary>Gets or sets a brief description of the monkey species.</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>Gets or sets the estimated wild population count.</summary>
    public int Population { get; set; }

    /// <summary>Gets or sets the image URL for the monkey species.</summary>
    public string Image { get; set; } = string.Empty;

    /// <summary>Gets or sets the latitude coordinate of the monkey's habitat.</summary>
    public double Latitude { get; set; }

    /// <summary>Gets or sets the longitude coordinate of the monkey's habitat.</summary>
    public double Longitude { get; set; }
}
