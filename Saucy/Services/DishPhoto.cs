namespace SaucyMVC.Services;

/// <summary>
/// The original menu pictures are finished cards: a plate above a white panel with the dish name and price
/// printed on it. Pages show the plate on its own, so the printed text is never cut off or repeated.
/// The database keeps the original paths, and pictures that are not listed here are shown unchanged.
/// </summary>
public static class DishPhoto
{
    public const string Fallback = "/legacy/Images/Icon.png";

    private static readonly Dictionary<string, string> Plates = new(StringComparer.OrdinalIgnoreCase)
    {
        ["/legacy/FamousOfferings/FOCF.png"] = "/images/dishes/chicken-fries.webp",
        ["/legacy/FamousOfferings/FOPBR.png"] = "/images/dishes/pork-bacon-ribs.webp",
        ["/legacy/FamousOfferings/FOPRB.png"] = "/images/dishes/pot-roast-beef.webp",
        ["/legacy/FamousOfferings/FOSF.png"] = "/images/dishes/saucy-fried-chicken.webp",
        ["/legacy/Pasta/PMA.png"] = "/images/dishes/mushroom-alfredo.webp",
        ["/legacy/Pasta/PTH.png"] = "/images/dishes/tomato-and-herb.webp",
        ["/legacy/Pasta/PTS.png"] = "/images/dishes/truly-spaghetti.webp",
        ["/legacy/SideDrinks/SDCGB.png"] = "/images/dishes/cheesy-garlic-bread.webp",
        ["/legacy/SideDrinks/SDIT.png"] = "/images/dishes/iced-tea.webp",
        ["/legacy/SideDrinks/SDPR.png"] = "/images/dishes/pesto-rice.webp",
        ["/legacy/SideDrinks/SDPT.png"] = "/images/dishes/potato-thins.webp"
    };

    public static string For(string? imagePath) =>
        string.IsNullOrWhiteSpace(imagePath) ? Fallback
        : Plates.TryGetValue(imagePath, out var plate) ? plate
        : imagePath;
}
