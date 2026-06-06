namespace FurnaceSim.Models
{
    /// <summary>
    /// Виды сырья, загружаемого в доменную печь.
    /// </summary>
    public enum MaterialType
    {
        /// <summary>Кокс — топливо.</summary>
        Coke,

        /// <summary>Железная руда.</summary>
        Ore,

        /// <summary>Флюс (известняк).</summary>
        Flux
    }
}
