namespace FleetManagement
{
    public class Driver
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string LicenseCategory { get; set; } = string.Empty;
        public int ExperienceYears { get; set; }

        public override string ToString()
        {
            return $"[{Id}] {FullName} | Категория: {LicenseCategory} | Стаж: {ExperienceYears} лет";
        }
    }
}
