namespace FurnaceSim.Models
{
    /// <summary>
    /// Конвейерный погрузчик — часть сырья теряется при транспортировке,
    /// зато он способен работать непрерывно.
    /// </summary>
    public sealed class ConveyorLoader : LoaderBase
    {
        private const double Efficiency = 0.9;

        public ConveyorLoader(string name, int capacity)
            : base(name, capacity)
        {
        }

        protected override int Transfer(MaterialType material, int amount)
        {
            return (int)(amount * Efficiency);
        }
    }
}
