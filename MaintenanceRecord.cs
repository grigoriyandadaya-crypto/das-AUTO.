using System;

namespace FleetManagement
{
    public class MaintenanceRecord
    {
        public int Id { get; set; }
        public int VehicleId { get; set; }
        public DateTime Date { get; set; }
        public string Description { get; set; } = string.Empty;
        public double Cost { get; set; }
        public double MileageAtService { get; set; }

        public override string ToString()
        {
            return $"[{Id}] {Date:dd.MM.yyyy} | Авто ID: {VehicleId} | Работы: {Description} | Стоимость: {Cost:F2} руб. | Пробег: {MileageAtService} км";
        }
    }
}
