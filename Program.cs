using System.Text;

namespace FleetManagement
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            var fleetService = new FleetService();
            bool isRunning = true;

            while (isRunning)
            {
                Console.Clear();
                Console.WriteLine("=== СИСТЕМА УПРАВЛЕНИЯ АВТОПАРКОМ ===");
                Console.WriteLine("1.  Список автомобилей");
                Console.WriteLine("2.  Список водителей");
                Console.WriteLine("3.  Добавить автомобиль");
                Console.WriteLine("4.  Добавить водителя");
                Console.WriteLine("5.  Отправить автомобиль в рейс");
                Console.WriteLine("6.  Завершить рейс (обновить пробег)");
                Console.WriteLine("--- Топливо и ТО ---");
                Console.WriteLine("7.  Зарегистрировать заправку топлива");
                Console.WriteLine("8.  Журнал заправок");
                Console.WriteLine("9.  Отправить автомобиль на ТО");
                Console.WriteLine("10. Записать выполненное ТО (вернуть в строй)");
                Console.WriteLine("11. Журнал технического обслуживания");
                Console.WriteLine("--- Отчётность и управление ---");
                Console.WriteLine("12. Сформировать отчёт по эксплуатации автопарка");
                Console.WriteLine("13. Удалить автомобиль");
                Console.WriteLine("0.  Выход");
                Console.Write("\nВыберите действие: ");

                string? choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        ShowVehicles(fleetService);
                        break;
                    case "2":
                        ShowDrivers(fleetService);
                        break;
                    case "3":
                        AddVehicleMenu(fleetService);
                        break;
                    case "4":
                        AddDriverMenu(fleetService);
                        break;
                    case "5":
                        SendOnTripMenu(fleetService);
                        break;
                    case "6":
                        CompleteTripMenu(fleetService);
                        break;
                    case "7":
                        AddFuelMenu(fleetService);
                        break;
                    case "8":
                        ShowFuelRecords(fleetService);
                        break;
                    case "9":
                        SendToMaintenanceMenu(fleetService);
                        break;
                    case "10":
                        RecordMaintenanceMenu(fleetService);
                        break;
                    case "11":
                        ShowMaintenanceRecords(fleetService);
                        break;
                    case "12":
                        ShowReportMenu(fleetService);
                        break;
                    case "13":
                        RemoveVehicleMenu(fleetService);
                        break;
                    case "0":
                        isRunning = false;
                        continue;
                    default:
                        Console.WriteLine("Неверный пункт меню.");
                        break;
                }

                Console.WriteLine("\nНажмите любую клавишу для продолжения...");
                Console.ReadKey();
            }
        }

        static void ShowVehicles(FleetService service)
        {
            Console.WriteLine("--- АВТОМОБИЛИ В ПАРКЕ ---");
            if (service.Vehicles.Count == 0)
            {
                Console.WriteLine("Список пуст.");
                return;
            }
            foreach (var v in service.Vehicles)
                Console.WriteLine(v);
        }

        static void ShowDrivers(FleetService service)
        {
            Console.WriteLine("--- ВОДИТЕЛИ ---");
            if (service.Drivers.Count == 0)
            {
                Console.WriteLine("Список пуст.");
                return;
            }
            foreach (var d in service.Drivers)
                Console.WriteLine(d);
        }

        static void AddVehicleMenu(FleetService service)
        {
            string brand = ReadString("Марка: ");
            string model = ReadString("Модель: ");
            string plate = ReadString("Госномер: ");
            int year = ReadInt("Год выпуска: ");
            double mileage = ReadDouble("Текущий пробег (км): ");

            service.AddVehicle(brand, model, plate, year, mileage);
            Console.WriteLine("Автомобиль успешно добавлен.");
        }

        static void AddDriverMenu(FleetService service)
        {
            string name = ReadString("ФИО водителя: ");
            string category = ReadString("Категория прав (например, B, C): ");
            int exp = ReadInt("Стаж вождения (лет): ");

            service.AddDriver(name, category, exp);
            Console.WriteLine("Водитель успешно добавлен.");
        }

        static void SendOnTripMenu(FleetService service)
        {
            ShowVehicles(service);
            Console.WriteLine();
            ShowDrivers(service);
            Console.WriteLine();

            int vehicleId = ReadInt("Введите ID автомобиля: ");
            int driverId = ReadInt("Введите ID водителя: ");

            Console.WriteLine(service.SendOnTrip(vehicleId, driverId));
        }

        static void CompleteTripMenu(FleetService service)
        {
            ShowVehicles(service);
            Console.WriteLine();

            int vehicleId = ReadInt("Введите ID автомобиля, вернувшегося из рейса: ");
            double distance = ReadDouble("Пройденное расстояние за рейс (км): ");

            Console.WriteLine(service.CompleteTrip(vehicleId, distance));
        }

        static void AddFuelMenu(FleetService service)
        {
            ShowVehicles(service);
            Console.WriteLine();

            int vehicleId = ReadInt("Введите ID автомобиля: ");
            double liters = ReadDouble("Количество заправленного топлива (л): ");
            double cost = ReadDouble("Общая стоимость заправки (руб.): ");

            Console.WriteLine(service.AddFuelRecord(vehicleId, liters, cost));
        }

        static void ShowFuelRecords(FleetService service)
        {
            Console.WriteLine("--- ЖУРНАЛ ЗАПРАВОК ---");
            if (service.FuelRecords.Count == 0)
            {
                Console.WriteLine("Записей о заправках пока нет.");
                return;
            }
            foreach (var f in service.FuelRecords)
                Console.WriteLine(f);
        }

        static void SendToMaintenanceMenu(FleetService service)
        {
            ShowVehicles(service);
            Console.WriteLine();

            int vehicleId = ReadInt("Введите ID автомобиля для отправки на ТО: ");
            Console.WriteLine(service.SendToMaintenance(vehicleId));
        }

        static void RecordMaintenanceMenu(FleetService service)
        {
            ShowVehicles(service);
            Console.WriteLine();

            int vehicleId = ReadInt("Введите ID автомобиля: ");
            string description = ReadString("Описание выполненных работ: ");
            double cost = ReadDouble("Стоимость обслуживания (руб.): ");

            Console.WriteLine(service.RecordMaintenance(vehicleId, description, cost));
        }

        static void ShowMaintenanceRecords(FleetService service)
        {
            Console.WriteLine("--- ЖУРНАЛ ТЕХНИЧЕСКОГО ОБСЛУЖИВАНИЯ ---");
            if (service.MaintenanceRecords.Count == 0)
            {
                Console.WriteLine("Записей о ТО пока нет.");
                return;
            }
            foreach (var m in service.MaintenanceRecords)
                Console.WriteLine(m);
        }

        static void ShowReportMenu(FleetService service)
        {
            string report = service.GenerateOperationReport();
            Console.WriteLine(report);

            Console.Write("Сохранить отчёт в текстовый файл? (д/н): ");
            string? answer = Console.ReadLine()?.Trim().ToLower();
            if (answer == "д" || answer == "y")
            {
                string fileName = service.SaveReportToFile(report);
                Console.WriteLine($"Отчёт сохранён в файл: {fileName}");
            }
        }

        static void RemoveVehicleMenu(FleetService service)
        {
            ShowVehicles(service);
            Console.WriteLine();

            int vehicleId = ReadInt("Введите ID автомобиля для удаления: ");
            bool removed = service.RemoveVehicle(vehicleId);
            Console.WriteLine(removed ? "Автомобиль удалён." : "Автомобиль с таким ID не найден.");
        }

        static string ReadString(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(input)) return input.Trim();
                Console.WriteLine("Поле не может быть пустым.");
            }
        }

        static int ReadInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(Console.ReadLine(), out int result)) return result;
                Console.WriteLine("Ошибка: введите целое число.");
            }
        }

        static double ReadDouble(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                if (double.TryParse(Console.ReadLine(), out double result)) return result;
                Console.WriteLine("Ошибка: введите корректное число.");
            }
        }
    }
}