using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace FurnaceSim.Models
{
    /// <summary>
    /// Фабрика погрузчиков (паттерн «Фабрика»).
    /// Использует РЕФЛЕКСИЮ: автоматически находит в сборке все реализации
    /// <see cref="ILoader"/> и создаёт их экземпляры динамически. Благодаря
    /// этому добавление нового типа погрузчика не требует правок остального кода.
    /// </summary>
    public static class LoaderFactory
    {
        /// <summary>Найти все конкретные типы, реализующие <see cref="ILoader"/>.</summary>
        public static IReadOnlyList<Type> DiscoverLoaderTypes()
        {
            Type contract = typeof(ILoader);

            return contract.Assembly
                .GetTypes()
                .Where(t => contract.IsAssignableFrom(t) && t.IsClass && !t.IsAbstract)
                .OrderBy(t => t.Name)
                .ToList();
        }

        /// <summary>Создать погрузчик указанного типа через рефлексию.</summary>
        public static ILoader Create(Type loaderType, string name, int capacity)
        {
            if (loaderType == null)
                throw new ArgumentNullException(nameof(loaderType));

            if (!typeof(ILoader).IsAssignableFrom(loaderType))
                throw new ArgumentException(
                    string.Format("Тип {0} не реализует ILoader.", loaderType.Name));

            ConstructorInfo ctor = loaderType.GetConstructor(new[] { typeof(string), typeof(int) });
            if (ctor == null)
                throw new InvalidOperationException(
                    string.Format("У типа {0} нет конструктора (string, int).", loaderType.Name));

            return (ILoader)ctor.Invoke(new object[] { name, capacity });
        }
    }
}
