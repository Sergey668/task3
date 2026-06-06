using System;

namespace FurnaceSim.Models
{
    /// <summary>
    /// Рабочий обслуживает печь: подвозит сырьё погрузчиком, когда оно
    /// заканчивается, и устраняет перегрев. Реализован как подписчик
    /// на события печи (паттерн «Наблюдатель»).
    /// </summary>
    public sealed class Worker : IDisposable
    {
        private readonly ILoader _loader;
        private readonly double _reloadAmount;
        private readonly double _coolingPower;

        private BlastFurnace _furnace;

        public Worker(string name, ILoader loader, double reloadAmount, double coolingPower)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Имя рабочего не задано.", nameof(name));

            Name = name;
            _loader = loader ?? throw new ArgumentNullException(nameof(loader));
            _reloadAmount = reloadAmount;
            _coolingPower = coolingPower;
        }

        public string Name { get; }

        public ILoader Loader => _loader;

        public int ReloadCount { get; private set; }

        public int InterventionCount { get; private set; }

        /// <summary>Событие действия рабочего — для журнала и анимации.</summary>
        public event FurnaceEventHandler ActionPerformed;

        /// <summary>Закрепить рабочего за печью и подписаться на её события.</summary>
        public void Assign(BlastFurnace furnace)
        {
            if (furnace == null)
                throw new ArgumentNullException(nameof(furnace));

            Release();

            _furnace = furnace;
            _furnace.MaterialDepleted += OnMaterialDepleted;
            _furnace.Overheated += OnOverheated;
        }

        /// <summary>Открепить рабочего и отписаться от событий.</summary>
        public void Release()
        {
            if (_furnace == null)
                return;

            _furnace.MaterialDepleted -= OnMaterialDepleted;
            _furnace.Overheated -= OnOverheated;
            _furnace = null;
        }

        private void OnMaterialDepleted(object sender, FurnaceEventArgs e)
        {
            int loaded = _loader.Load(MaterialType.Coke, (int)_reloadAmount);
            _furnace.AddMaterial(loaded);
            ReloadCount++;

            ActionPerformed?.Invoke(this, new FurnaceEventArgs(
                e.FurnaceName, e.Temperature, e.MaterialLevel,
                string.Format("{0}: загрузил {1} ед. сырья ({2})", Name, loaded, _loader.Name)));
        }

        private void OnOverheated(object sender, FurnaceEventArgs e)
        {
            _furnace.Cool(_coolingPower);
            InterventionCount++;

            ActionPerformed?.Invoke(this, new FurnaceEventArgs(
                e.FurnaceName, e.Temperature, e.MaterialLevel,
                string.Format("{0}: устраняет перегрев (−{1:F0}°)", Name, _coolingPower)));
        }

        public void Dispose()
        {
            Release();
        }
    }
}
