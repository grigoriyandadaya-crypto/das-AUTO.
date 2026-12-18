using System;

namespace FleetManagement
{
    public class FuelRecord
    {
        public int Id { get; set; }
        public int VehicleId { get; set; }
        public DateTime Date { get; set; }
        public double Liters { get; set; }
        public double Cost { get; set; }
        public double MileageAtRefuel { get; set; }

        public override string ToString()
        {
            return $"[{Id}] {Date:dd.MM.yyyy HH:mm} | Авто ID: {VehicleId} | Объём: {Liters:F1} л | Сумма: {Cost:F2} руб. | Пробег: {MileageAtRefuel} км";
        }
    }
}