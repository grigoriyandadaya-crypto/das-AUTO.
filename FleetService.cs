using System.Text;
using System.Text.Json;

namespace FleetManagement
{
    public class FleetService
    {
        private const string FilePath = "fleet_data.json";

        public List<Vehicle> Vehicles { get; private set; } = new();
        public List<Driver> Drivers { get; private set; } = new();
        public List<FuelRecord> FuelRecords { get; private set; } = new();
        public List<MaintenanceRecord> MaintenanceRecords { get; private set; } = new();

        private class FleetData
        {
            public List<Vehicle> Vehicles { get; set; } = new();
            public List<Driver> Drivers { get; set; } = new();
            public List<FuelRecord> FuelRecords { get; set; } = new();
            public List<MaintenanceRecord> MaintenanceRecords { get; set; } = new();
        }

        public FleetService()
        {
            LoadData();
        }

        public void AddVehicle(string brand, string model, string plate, int year, double mileage)
        {
            int newId = Vehicles.Count > 0 ? Vehicles.Max(v => v.Id) + 1 : 1;
            Vehicles.Add(new Vehicle
            {
                Id = newId,
                Brand = brand,
                Model = model,
                LicensePlate = plate,
                Year = year,
                Mileage = mileage,
                Status = VehicleStatus.Available
            });
            SaveData();
        }

        public bool RemoveVehicle(int id)
        {
            var vehicle = Vehicles.FirstOrDefault(v => v.Id == id);
            if (vehicle == null) return false;

            Vehicles.Remove(vehicle);
            SaveData();
            return true;
        }

        public void AddDriver(string fullName, string category, int experience)
        {
            int newId = Drivers.Count > 0 ? Drivers.Max(d => d.Id) + 1 : 1;
            Drivers.Add(new Driver
            {
                Id = newId,
                FullName = fullName,
                LicenseCategory = category,
                ExperienceYears = experience
            });
            SaveData();
        }

        public string SendOnTrip(int vehicleId, int driverId)
        {
            var vehicle = Vehicles.FirstOrDefault(v => v.Id == vehicleId);
            if (vehicle == null) return "Ошибка: автомобиль не найден.";
            if (vehicle.Status != VehicleStatus.Available) return "Ошибка: автомобиль сейчас занят или на ТО.";

            var driver = Drivers.FirstOrDefault(d => d.Id == driverId);
            if (driver == null) return "Ошибка: водитель не найден.";
            if (Vehicles.Any(v => v.DriverId == driverId && v.Status == VehicleStatus.OnTrip))
                return "Ошибка: этот водитель уже находится в рейсе.";

            vehicle.DriverId = driverId;
            vehicle.Status = VehicleStatus.OnTrip;
            SaveData();
            return $"Автомобиль {vehicle.Brand} ({vehicle.LicensePlate}) отправлен в рейс. Водитель: {driver.FullName}.";
        }

        public string CompleteTrip(int vehicleId, double tripDistance)
        {
            var vehicle = Vehicles.FirstOrDefault(v => v.Id == vehicleId);
            if (vehicle == null) return "Ошибка: автомобиль не найден.";
            if (vehicle.Status != VehicleStatus.OnTrip) return "Ошибка: автомобиль не находится в рейсе.";
            if (tripDistance < 0) return "Ошибка: пробег не может быть отрицательным.";

            vehicle.Mileage += tripDistance;
            vehicle.DriverId = null;
            vehicle.Status = VehicleStatus.Available;
            SaveData();
            return $"Рейс завершён. Новый пробег автомобиля: {vehicle.Mileage} км.";
        }

        // --- Учёт топлива ---
        public string AddFuelRecord(int vehicleId, double liters, double cost)
        {
            var vehicle = Vehicles.FirstOrDefault(v => v.Id == vehicleId);
            if (vehicle == null) return "Ошибка: автомобиль не найден.";
            if (liters <= 0) return "Ошибка: объём топлива должен быть больше нуля.";
            if (cost < 0) return "Ошибка: стоимость не может быть отрицательной.";

            int newId = FuelRecords.Count > 0 ? FuelRecords.Max(f => f.Id) + 1 : 1;
            FuelRecords.Add(new FuelRecord
            {
                Id = newId,
                VehicleId = vehicleId,
                Date = DateTime.Now,
                Liters = liters,
                Cost = cost,
                MileageAtRefuel = vehicle.Mileage
            });

            SaveData();
            return $"Заправка зарегистрирована: {liters:F1} л на сумму {cost:F2} руб. для {vehicle.Brand} ({vehicle.LicensePlate}).";
        }

        // --- Учёт технического обслуживания ---
        public string SendToMaintenance(int vehicleId)
        {
            var vehicle = Vehicles.FirstOrDefault(v => v.Id == vehicleId);
            if (vehicle == null) return "Ошибка: автомобиль не найден.";
            if (vehicle.Status == VehicleStatus.OnTrip) return "Ошибка: нельзя отправить на ТО машину, которая в рейсе.";
            if (vehicle.Status == VehicleStatus.InMaintenance) return "Автомобиль уже находится на ТО.";

            vehicle.Status = VehicleStatus.InMaintenance;
            SaveData();
            return $"Автомобиль {vehicle.Brand} ({vehicle.LicensePlate}) отправлен на техническое обслуживание.";
        }

        public string RecordMaintenance(int vehicleId, string description, double cost)
        {
            var vehicle = Vehicles.FirstOrDefault(v => v.Id == vehicleId);
            if (vehicle == null) return "Ошибка: автомобиль не найден.";
            if (vehicle.Status == VehicleStatus.OnTrip) return "Ошибка: автомобиль находится в рейсе.";
            if (cost < 0) return "Ошибка: стоимость работ не может быть отрицательной.";

            int newId = MaintenanceRecords.Count > 0 ? MaintenanceRecords.Max(m => m.Id) + 1 : 1;
            MaintenanceRecords.Add(new MaintenanceRecord
            {
                Id = newId,
                VehicleId = vehicleId,
                Date = DateTime.Now,
                Description = description,
                Cost = cost,
                MileageAtService = vehicle.Mileage
            });

            vehicle.Status = VehicleStatus.Available;
            SaveData();
            return $"ТО зарегистрировано ({description}, {cost:F2} руб.). Автомобиль готов к работе.";
        }

        // --- Формирование отчётов ---
        public string GenerateOperationReport()
        {
            var sb = new StringBuilder();
            sb.AppendLine("============================================================");
            sb.AppendLine($"ОТЧЁТ ПО ЭКСПЛУАТАЦИИ АВТОПАРКА от {DateTime.Now:dd.MM.yyyy HH:mm}");
            sb.AppendLine("============================================================");

            int availableCount = Vehicles.Count(v => v.Status == VehicleStatus.Available);
            int onTripCount = Vehicles.Count(v => v.Status == VehicleStatus.OnTrip);
            int maintenanceCount = Vehicles.Count(v => v.Status == VehicleStatus.InMaintenance);
            double totalMileage = Vehicles.Sum(v => v.Mileage);

            double totalLiters = FuelRecords.Sum(f => f.Liters);
            double totalFuelCost = FuelRecords.Sum(f => f.Cost);
            double totalMaintenanceCost = MaintenanceRecords.Sum(m => m.Cost);
            double totalExpenses = totalFuelCost + totalMaintenanceCost;

            sb.AppendLine("\n1. ОБЩАЯ СВОДКА ПО ПАРКУ:");
            sb.AppendLine($"   Всего автомобилей: {Vehicles.Count} (Свободно: {availableCount}, В рейсе: {onTripCount}, На ТО: {maintenanceCount})");
            sb.AppendLine($"   Всего водителей: {Drivers.Count}");
            sb.AppendLine($"   Суммарный пробег автопарка: {totalMileage:F1} км");

            sb.AppendLine("\n2. ФИНАНСОВЫЕ И ТОПЛИВНЫЕ ПОКАЗАТЕЛИ:");
            sb.AppendLine($"   Всего заправок: {FuelRecords.Count} | Общий объём: {totalLiters:F1} л");
            sb.AppendLine($"   Затраты на топливо: {totalFuelCost:F2} руб.");
            sb.AppendLine($"   Проведено ТО: {MaintenanceRecords.Count} | Затраты на ТО: {totalMaintenanceCost:F2} руб.");
            sb.AppendLine($"   ИТОГО эксплуатационных расходов: {totalExpenses:F2} руб.");

            sb.AppendLine("\n3. ДЕТАЛИЗАЦИЯ ПО АВТОМОБИЛЯМ:");
            if (Vehicles.Count == 0)
            {
                sb.AppendLine("   Автомобили отсутствуют.");
            }
            else
            {
                foreach (var v in Vehicles)
                {
                    double vFuelLiters = FuelRecords.Where(f => f.VehicleId == v.Id).Sum(f => f.Liters);
                    double vFuelCost = FuelRecords.Where(f => f.VehicleId == v.Id).Sum(f => f.Cost);
                    double vMaintCost = MaintenanceRecords.Where(m => m.VehicleId == v.Id).Sum(m => m.Cost);
                    int vMaintCount = MaintenanceRecords.Count(m => m.VehicleId == v.Id);

                    sb.AppendLine($"   - [{v.Id}] {v.Brand} {v.Model} ({v.LicensePlate}) | Статус: {v.GetStatusText()}");
                    sb.AppendLine($"     Пробег: {v.Mileage:F1} км | Топливо: {vFuelLiters:F1} л ({vFuelCost:F2} руб.) | ТО: {vMaintCount} шт. ({vMaintCost:F2} руб.) | Всего затрат: {(vFuelCost + vMaintCost):F2} руб.");
                }
            }

            sb.AppendLine("============================================================");
            return sb.ToString();
        }

        public string SaveReportToFile(string reportContent)
        {
            string fileName = $"fleet_report_{DateTime.Now:yyyyMMdd_HHmmss}.txt";
            File.WriteAllText(fileName, reportContent, Encoding.UTF8);
            return fileName;
        }

        private void SaveData()
        {
            var data = new FleetData
            {
                Vehicles = Vehicles,
                Drivers = Drivers,
                FuelRecords = FuelRecords,
                MaintenanceRecords = MaintenanceRecords
            };
            string json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(FilePath, json);
        }

        private void LoadData()
        {
            if (File.Exists(FilePath))
            {
                string json = File.ReadAllText(FilePath);
                var data = JsonSerializer.Deserialize<FleetData>(json);
                if (data != null)
                {
                    Vehicles = data.Vehicles ?? new();
                    Drivers = data.Drivers ?? new();
                    FuelRecords = data.FuelRecords ?? new();
                    MaintenanceRecords = data.MaintenanceRecords ?? new();
                    return;
                }
            }

            // Тестовые данные при первом запуске
            AddDriver("Иванов Иван Иванович", "B, C", 8);
            AddDriver("Петров Алексей Сергеевич", "B", 4);
            AddVehicle("Ford", "Transit", "А123ВС77", 2021, 54200);
            AddVehicle("Toyota", "Camry", "Е456КХ77", 2022, 31800);
            AddVehicle("ГАЗ", "Газель Next", "М789ОР77", 2020, 89500);

            AddFuelRecord(1, 55.0, 3190.00);
            AddFuelRecord(2, 42.5, 2550.00);
            RecordMaintenance(3, "Плановая замена масла и фильтров", 7800.00);
        }
    }
}