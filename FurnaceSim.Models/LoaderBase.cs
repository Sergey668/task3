using System;

namespace FurnaceSim.Models
{
    /// <summary>
    /// Базовая реализация погрузчика. Инкапсулирует общую логику и
    /// делегирует способ доставки наследникам (паттерн «Шаблонный метод»).
    /// </summary>
    public abstract class LoaderBase : ILoader
    {
        protected LoaderBase(string name, int capacity)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Имя погрузчика не задано.", nameof(name));
            if (capacity <= 0)
                throw new ArgumentOutOfRangeException(nameof(capacity), "Ёмкость должна быть положительной.");

            Name = name;
            Capacity = capacity;
        }

        public string Name { get; }

        public int Capacity { get; }

        public int Load(MaterialType material, int requestedAmount)
        {
            if (requestedAmount <= 0)
                return 0;

            int amount = Math.Min(requestedAmount, Capacity);
            return Transfer(material, amount);
        }

        /// <summary>
        /// Доставка сырья конкретным типом погрузчика.
        /// </summary>
        protected abstract int Transfer(MaterialType material, int amount);
    }
}
