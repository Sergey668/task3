using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using FurnaceSim.Models;

namespace FurnaceSim.App.ViewModels
{
    /// <summary>
    /// Главная ViewModel. Хранит коллекцию печей, ведёт журнал событий и
    /// предоставляет команды для добавления/удаления и запуска моделей.
    /// </summary>
    public sealed class MainViewModel : ViewModelBase
    {
        private readonly Random _random = new Random();
        private readonly IReadOnlyList<Type> _loaderTypes;
        private int _counter;

        public MainViewModel()
        {
            // РЕФЛЕКСИЯ: получаем все доступные типы погрузчиков один раз.
            _loaderTypes = LoaderFactory.DiscoverLoaderTypes();

            AddFurnaceCommand = new RelayCommand(_ => AddFurnace());
            RemoveFurnaceCommand = new RelayCommand(
                p => RemoveFurnace(p as FurnaceViewModel),
                p => p is FurnaceViewModel);
            StartAllCommand = new RelayCommand(_ => ForEachFurnace(f => f.Start()));
            StopAllCommand = new RelayCommand(_ => ForEachFurnace(f => f.Stop()));
        }

        public ObservableCollection<FurnaceViewModel> Furnaces { get; } =
            new ObservableCollection<FurnaceViewModel>();

        public ObservableCollection<string> Log { get; } =
            new ObservableCollection<string>();

        public ICommand AddFurnaceCommand { get; }
        public ICommand RemoveFurnaceCommand { get; }
        public ICommand StartAllCommand { get; }
        public ICommand StopAllCommand { get; }

        private void AddFurnace()
        {
            _counter++;

            // Значения настроек инициализируются ЗДЕСЬ (вне класса печи)
            // и передаются в конструктор как параметры.
            BlastFurnace furnace = new BlastFurnace(
                name: "Печь №" + _counter,
                maxTemperature: 1600,
                overheatThreshold: 1200,
                maxMaterial: 100,
                burnRate: 0.7,
                heatRate: 10,
                coolRate: 4,
                overheatProbability: 0.08,
                tickIntervalMs: 150,
                random: _random);

            // Тип погрузчика выбирается из найденных рефлексией и создаётся фабрикой.
            Type loaderType = _loaderTypes[(_counter - 1) % _loaderTypes.Count];
            ILoader loader = LoaderFactory.Create(loaderType, loaderType.Name + "-" + _counter, 40);

            Worker worker = new Worker("Рабочий " + _counter, loader, reloadAmount: 60, coolingPower: 250);
            worker.Assign(furnace);

            FurnaceViewModel viewModel = new FurnaceViewModel(furnace, worker);
            viewModel.LogMessage += (_, message) => AddLog(message);

            Furnaces.Add(viewModel);
            viewModel.Start();

            AddLog(string.Format("Добавлена {0} (погрузчик: {1}).", furnace.Name, loader.Name));
        }

        private void RemoveFurnace(FurnaceViewModel viewModel)
        {
            if (viewModel == null)
                return;

            string name = viewModel.FurnaceName;
            viewModel.Dispose();
            Furnaces.Remove(viewModel);

            AddLog(string.Format("{0} остановлена и удалена.", name));
        }

        private void ForEachFurnace(Action<FurnaceViewModel> action)
        {
            foreach (FurnaceViewModel furnace in Furnaces)
                action(furnace);
        }

        private void AddLog(string message)
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                Log.Insert(0, string.Format("{0:HH:mm:ss}  {1}", DateTime.Now, message));
                if (Log.Count > 200)
                    Log.RemoveAt(Log.Count - 1);
            });
        }
    }
}
