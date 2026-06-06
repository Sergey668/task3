using System;
using System.Threading;

namespace FurnaceSim.Models
{
    /// <summary>
    /// Собственный тип делегата для событий печи
    /// (задание требует продемонстрировать работу с делегатами/событиями).
    /// </summary>
    public delegate void FurnaceEventHandler(object sender, FurnaceEventArgs e);

    /// <summary>
    /// Доменная печь. Сама ведёт свой жизненный цикл в фоновом потоке:
    /// расходует сырьё, нагревается и сигнализирует о ключевых ситуациях
    /// через события (закончился материал, перегрев).
    /// </summary>
    public sealed class BlastFurnace : IDisposable
    {
        private readonly object _sync = new object();
        private readonly Random _random;

        private Thread _engineThread;
        private volatile bool _isRunning;
        private bool _materialDepletedRaised;

        /// <summary>
        /// Все параметры передаются извне — внутри конструктора ничего
        /// «жёстко» не задаётся (см. требование к инициализации значений вне класса).
        /// </summary>
        public BlastFurnace(
            string name,
            double maxTemperature,
            double overheatThreshold,
            double maxMaterial,
            double burnRate,
            double heatRate,
            double coolRate,
            double overheatProbability,
            int tickIntervalMs,
            Random random)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Имя печи не задано.", nameof(name));

            Name = name;
            MaxTemperature = maxTemperature;
            OverheatThreshold = overheatThreshold;
            MaxMaterial = maxMaterial;
            BurnRate = burnRate;
            HeatRate = heatRate;
            CoolRate = coolRate;
            OverheatProbability = overheatProbability;
            TickIntervalMs = tickIntervalMs;
            _random = random ?? throw new ArgumentNullException(nameof(random));

            // Начальное состояние. Конкретные числа пришли как параметры,
            // поэтому это настройка полей, а не их жёсткая инициализация.
            Temperature = RoomTemperature;
            MaterialLevel = maxMaterial;
        }

        public const double RoomTemperature = 20.0;

        // --- Неизменяемые характеристики печи ---
        public string Name { get; }
        public double MaxTemperature { get; }
        public double OverheatThreshold { get; }
        public double MaxMaterial { get; }
        public double BurnRate { get; }
        public double HeatRate { get; }
        public double CoolRate { get; }
        public double OverheatProbability { get; }
        public int TickIntervalMs { get; }

        // --- Текущее состояние ---
        public double Temperature { get; private set; }
        public double MaterialLevel { get; private set; }
        public bool IsRunning => _isRunning;

        // --- События задачи ---

        /// <summary>Закончился материал.</summary>
        public event FurnaceEventHandler MaterialDepleted;

        /// <summary>Перегрев (возникает с некоторой вероятностью).</summary>
        public event FurnaceEventHandler Overheated;

        /// <summary>Служебное событие: состояние изменилось (для обновления интерфейса).</summary>
        public event FurnaceEventHandler StateChanged;

        public void Start()
        {
            lock (_sync)
            {
                if (_isRunning)
                    return;

                _isRunning = true;
                _engineThread = new Thread(Run)
                {
                    IsBackground = true,
                    Name = "Furnace-" + Name
                };
            }

            _engineThread.Start();
        }

        public void Stop()
        {
            _isRunning = false;
        }

        /// <summary>Добавить сырьё (вызывает рабочий через погрузчик).</summary>
        public void AddMaterial(double amount)
        {
            if (amount <= 0)
                return;

            lock (_sync)
            {
                MaterialLevel = Math.Min(MaxMaterial, MaterialLevel + amount);
                if (MaterialLevel > 0)
                    _materialDepletedRaised = false;
            }
        }

        /// <summary>Снизить температуру (реакция рабочего на перегрев).</summary>
        public void Cool(double amount)
        {
            if (amount <= 0)
                return;

            lock (_sync)
            {
                Temperature = Math.Max(RoomTemperature, Temperature - amount);
            }
        }

        private void Run()
        {
            while (_isRunning)
            {
                Step();
                Thread.Sleep(TickIntervalMs);
            }
        }

        /// <summary>Один такт работы печи.</summary>
        private void Step()
        {
            bool depleted = false;
            bool overheated = false;
            double temperature;
            double materialLevel;

            lock (_sync)
            {
                if (MaterialLevel > 0)
                {
                    MaterialLevel = Math.Max(0, MaterialLevel - BurnRate);
                    Temperature += HeatRate;
                }
                else
                {
                    // Без топлива печь остывает.
                    Temperature = Math.Max(RoomTemperature, Temperature - CoolRate);

                    if (!_materialDepletedRaised)
                    {
                        _materialDepletedRaised = true;
                        depleted = true;
                    }
                }

                // Естественные теплопотери на каждом такте.
                Temperature = Math.Max(RoomTemperature, Temperature - CoolRate * 0.25);

                // Проверка перегрева — с некоторой вероятностью,
                // растущей по мере приближения к предельной температуре.
                if (Temperature >= OverheatThreshold)
                {
                    double excess = (Temperature - OverheatThreshold)
                                    / Math.Max(1.0, MaxTemperature - OverheatThreshold);
                    double probability = OverheatProbability * (0.5 + excess);

                    if (_random.NextDouble() < probability || Temperature >= MaxTemperature)
                        overheated = true;
                }

                temperature = Temperature;
                materialLevel = MaterialLevel;
            }

            // События поднимаем вне блокировки, чтобы подписчики
            // не удерживали _sync во время своей работы.
            StateChanged?.Invoke(this,
                new FurnaceEventArgs(Name, temperature, materialLevel, "tick"));

            if (depleted)
                MaterialDepleted?.Invoke(this,
                    new FurnaceEventArgs(Name, temperature, materialLevel, "Закончился материал"));

            if (overheated)
                Overheated?.Invoke(this,
                    new FurnaceEventArgs(Name, temperature, materialLevel, "Перегрев печи"));
        }

        public void Dispose()
        {
            Stop();
        }
    }
}
