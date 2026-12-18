namespace FleetManagement
{
    public enum VehicleStatus
    {
        Available,      // Свободен
        OnTrip,         // В рейсе
        InMaintenance   // На техобслуживании (ТО)
    }

    public class Vehicle
    {
        public int Id { get; set; }
        public string Brand { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public string LicensePlate { get; set; } = string.Empty;
        public int Year { get; set; }
        public double Mileage { get; set; }
        public VehicleStatus Status { get; set; } = VehicleStatus.Available;
        public int? DriverId { get; set; }

        public string GetStatusText()
        {
            return Status switch
            {
                VehicleStatus.Available => "Свободен",
                VehicleStatus.OnTrip => "В рейсе",
                VehicleStatus.InMaintenance => "На ТО",
                _ => "Неизвестно"
            };
        }

        public override string ToString()
        {
            string driverInfo = DriverId.HasValue ? $"Водитель ID: {DriverId}" : "Без водителя";
            return $"[{Id}] {Brand} {Model} ({Year} г.) | Госномер: {LicensePlate} | Пробег: {Mileage} км | Статус: {GetStatusText()} | {driverInfo}";
        }
    }
}
