namespace FurnaceSim.Models
{
    /// <summary>
    /// Скиповый (крановый) погрузчик — доставляет сырьё без потерь.
    /// </summary>
    public sealed class CraneLoader : LoaderBase
    {
        public CraneLoader(string name, int capacity)
            : base(name, capacity)
        {
        }

        protected override int Transfer(MaterialType material, int amount)
        {
            // Кран загружает порционно и отдаёт ровно запрошенный объём.
            return amount;
        }
    }
}
