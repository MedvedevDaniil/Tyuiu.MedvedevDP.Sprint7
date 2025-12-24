namespace Tyuiu.MedvedevDP.Sprint7.Project.V8.Lib
{
    public class Driver
    {
        public string TabNumber { get; set; }
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public DateTime BirthDate { get; set; }
        public int Experience { get; set; }
        public decimal Salary { get; set; }
    }

    public class DriverManager
    {
        public List<Driver> Drivers { get; set; }

        public DriverManager()
        {
            Drivers = new List<Driver>();
        }

        public void DeleteDriver(string tabNumber)
        {
            Driver driverToRemove = null;
            foreach (var d in Drivers)
            {
                if (d.TabNumber == tabNumber)
                {
                    driverToRemove = d;
                    break;
                }
            }

            if (driverToRemove != null)
            {
                Drivers.Remove(driverToRemove);
            }
        }

        public void AddDriver(Driver driver)
        {
            Drivers.Add(driver);
        }

        public void EditDriver(Driver driver)
        {
            // поиск водителя
            foreach (var existingDriver in Drivers)
            {
                if (existingDriver.TabNumber == driver.TabNumber)
                {
                    existingDriver.LastName = driver.LastName;
                    existingDriver.FirstName = driver.FirstName;
                    existingDriver.MiddleName = driver.MiddleName;
                    existingDriver.BirthDate = driver.BirthDate;
                    existingDriver.Experience = driver.Experience;
                    existingDriver.Salary = driver.Salary;
                    break;
                }
            }
        }
        public List<Driver> SearchDrivers(string searchTerm)
        {
            List<Driver> result = new List<Driver>();

            // если строка поиска пуста, возвращаем пустой список или все элементы 
            if (string.IsNullOrEmpty(searchTerm)) return result;

            string term = searchTerm.ToLower(); // убираем заглавные

            foreach (var d in Drivers)
            {
                if (d.LastName.ToLower().Contains(term) ||
                    d.FirstName.ToLower().Contains(term) ||
                    d.MiddleName.ToLower().Contains(term))
                {
                    result.Add(d);
                }
            }
            return result;
        }

        public void SortDriversBySalary()
        {
            // сортировка ( тест )
            Drivers.Sort((x, y) => x.Salary.CompareTo(y.Salary));
        }
        public List<Driver> FilterDriversByExperience(int minExperience, int maxExperience)
        {
            List<Driver> result = new List<Driver>();
            foreach (var d in Drivers)
            {
                if (d.Experience >= minExperience && d.Experience <= maxExperience)
                {
                    result.Add(d);
                }
            }
            return result;
        }

        public (int Count, decimal TotalSalary, decimal AverageSalary, decimal MinSalary, decimal MaxSalary) GetStatistics()
        {
            if (Drivers.Count == 0)
            {
                return (0, 0, 0, 0, 0);
            }

            int count = Drivers.Count;
            decimal totalSalary = 0;
            decimal minSalary = Drivers[0].Salary;
            decimal maxSalary = Drivers[0].Salary;

            foreach (var d in Drivers)
            {
                totalSalary += d.Salary;

                if (d.Salary < minSalary) minSalary = d.Salary;
                if (d.Salary > maxSalary) maxSalary = d.Salary;
            }

            decimal averageSalary = totalSalary / count;

            return (count, totalSalary, averageSalary, minSalary, maxSalary);
        }
    }
    public class CSVManager
    {
        // собираем строки в список и пишем всё сразу
        public void SaveToCSV(List<Driver> drivers, string filePath)
        {
            var lines = new List<string>();

            lines.Add("TabNumber,LastName,FirstName,MiddleName,BirthDate,Experience,Salary");

            // проходим по всем водителям и превращаем их в строки
            foreach (var driver in drivers)
            {
                string line = $"{driver.TabNumber},{driver.LastName},{driver.FirstName},{driver.MiddleName},{driver.BirthDate.ToShortDateString()},{driver.Experience},{driver.Salary}";
                lines.Add(line);
            }
            File.WriteAllLines(filePath, lines);
        }

        // читаем всё в массив строк и перебираем
        public List<Driver> LoadFromCSV(string filePath)
        {
            var drivers = new List<Driver>();

            // проверка наличия файла перед чтением
            if (!File.Exists(filePath))
            {
                return drivers;
            }

            string[] lines = File.ReadAllLines(filePath);

            // начинаем с i = 1, чтобы пропустить заголовок
            for (int i = 1; i < lines.Length; i++)
            {
                string line = lines[i];

                // пропускаем пустые строки, если они есть
                if (string.IsNullOrWhiteSpace(line)) continue;

                var values = line.Split(',');

                if (values.Length >= 7)
                {
                    var driver = new Driver();
                    driver.TabNumber = values[0];
                    driver.LastName = values[1];
                    driver.FirstName = values[2];
                    driver.MiddleName = values[3];
                    driver.BirthDate = DateTime.Parse(values[4]);
                    driver.Experience = int.Parse(values[5]);
                    driver.Salary = decimal.Parse(values[6]);

                    drivers.Add(driver);
                }
            }

            return drivers;
        }
    }
}