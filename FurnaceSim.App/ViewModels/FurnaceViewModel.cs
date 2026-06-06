using System;
using FurnaceSim.Models;

namespace FurnaceSim.App.ViewModels
{
    /// <summary>
    /// ViewModel одной печи. Подписывается на доменные события и
    /// транслирует состояние модели в свойства, удобные для привязки.
    /// </summary>
    public sealed class FurnaceViewModel : ViewModelBase, IDisposable
    {
        private readonly BlastFurnace _furnace;
        private readonly Worker _worker;

        private double _temperature;
        private double _materialLevel;
        private string _status;
        private bool _isOverheating;

        public FurnaceViewModel(BlastFurnace furnace, Worker worker)
        {
            _furnace = furnace ?? throw new ArgumentNullException(nameof(furnace));
            _worker = worker ?? throw new ArgumentNullException(nameof(worker));

            _furnace.StateChanged += OnStateChanged;
            _furnace.MaterialDepleted += OnMaterialDepleted;
            _furnace.Overheated += OnOverheated;
            _worker.ActionPerformed += OnWorkerAction;

            _temperature = furnace.Temperature;
            _materialLevel = furnace.MaterialLevel;
            _status = "Готова к работе";
        }

        // --- Статические данные для отображения ---
        public string FurnaceName => _furnace.Name;
        public string WorkerName => _worker.Name;
        public string LoaderName => _worker.Loader.Name;
        public double MaxTemperature => _furnace.MaxTemperature;
        public double MaxMaterial => _furnace.MaxMaterial;
        public double OverheatThreshold => _furnace.OverheatThreshold;

        // --- Динамические данные ---
        public double Temperature
        {
            get => _temperature;
            private set
            {
                if (SetField(ref _temperature, value))
                {
                    OnPropertyChanged(nameof(TemperaturePercent));
                    OnPropertyChanged(nameof(TemperatureText));
                }
            }
        }

        public double MaterialLevel
        {
            get => _materialLevel;
            private set
            {
                if (SetField(ref _materialLevel, value))
                {
                    OnPropertyChanged(nameof(MaterialPercent));
                    OnPropertyChanged(nameof(MaterialText));
                }
            }
        }

        public double TemperaturePercent =>
            MaxTemperature > 0 ? Math.Min(1.0, Temperature / MaxTemperature) : 0.0;

        public double MaterialPercent =>
            MaxMaterial > 0 ? Math.Min(1.0, MaterialLevel / MaxMaterial) : 0.0;

        public string TemperatureText => string.Format("{0:F0} °C", Temperature);
        public string MaterialText => string.Format("{0:F0} / {1:F0}", MaterialLevel, MaxMaterial);

        public string Status
        {
            get => _status;
            private set => SetField(ref _status, value);
        }

        public bool IsOverheating
        {
            get => _isOverheating;
            private set => SetField(ref _isOverheating, value);
        }

        public bool IsRunning => _furnace.IsRunning;
        public int ReloadCount => _worker.ReloadCount;
        public int InterventionCount => _worker.InterventionCount;

        /// <summary>Сообщение для общего журнала событий.</summary>
        public event EventHandler<string> LogMessage;

        public void Start()
        {
            _furnace.Start();
            Status = "Работает";
            OnPropertyChanged(nameof(IsRunning));
        }

        public void Stop()
        {
            _furnace.Stop();
            Status = "Остановлена";
            OnPropertyChanged(nameof(IsRunning));
        }

        private void OnStateChanged(object sender, FurnaceEventArgs e)
        {
            Temperature = e.Temperature;
            MaterialLevel = e.MaterialLevel;

            if (IsOverheating && e.Temperature < OverheatThreshold)
            {
                IsOverheating = false;
                if (Status == "ПЕРЕГРЕВ")
                    Status = "Работает";
            }
        }

        private void OnMaterialDepleted(object sender, FurnaceEventArgs e)
        {
            Status = "Нет материала";
            RaiseLog(string.Format("{0}: {1}", e.FurnaceName, e.Message));
        }

        private void OnOverheated(object sender, FurnaceEventArgs e)
        {
            IsOverheating = true;
            Status = "ПЕРЕГРЕВ";
            RaiseLog(string.Format("{0}: {1} ({2:F0}°)", e.FurnaceName, e.Message, e.Temperature));
            OnPropertyChanged(nameof(InterventionCount));
        }

        private void OnWorkerAction(object sender, FurnaceEventArgs e)
        {
            RaiseLog(e.Message);
            OnPropertyChanged(nameof(ReloadCount));
            OnPropertyChanged(nameof(InterventionCount));
        }

        private void RaiseLog(string message)
        {
            LogMessage?.Invoke(this, message);
        }

        public void Dispose()
        {
            _furnace.StateChanged -= OnStateChanged;
            _furnace.MaterialDepleted -= OnMaterialDepleted;
            _furnace.Overheated -= OnOverheated;
            _worker.ActionPerformed -= OnWorkerAction;

            _worker.Dispose();
            _furnace.Dispose();
        }
    }
}
