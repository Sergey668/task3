using System;

namespace FurnaceSim.Models
{
    /// <summary>
    /// Данные, передаваемые в обработчики событий доменной печи.
    /// </summary>
    public class FurnaceEventArgs : EventArgs
    {
        public FurnaceEventArgs(string furnaceName, double temperature, double materialLevel, string message)
        {
            FurnaceName = furnaceName;
            Temperature = temperature;
            MaterialLevel = materialLevel;
            Message = message;
            Timestamp = DateTime.Now;
        }

        public string FurnaceName { get; }

        public double Temperature { get; }

        public double MaterialLevel { get; }

        public string Message { get; }

        public DateTime Timestamp { get; }
    }
}
