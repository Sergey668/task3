namespace FurnaceSim.Models
{
    /// <summary>
    /// Погрузчик — устройство, способное загружать сырьё в печь.
    /// По заданию это интерфейс модели.
    /// </summary>
    public interface ILoader
    {
        /// <summary>Название (марка) погрузчика.</summary>
        string Name { get; }

        /// <summary>Максимальный объём сырья, перемещаемый за один проход.</summary>
        int Capacity { get; }

        /// <summary>
        /// Загрузить сырьё. Возвращает фактически доставленный объём
        /// (может отличаться от запрошенного из‑за ограничений погрузчика).
        /// </summary>
        int Load(MaterialType material, int requestedAmount);
    }
}
