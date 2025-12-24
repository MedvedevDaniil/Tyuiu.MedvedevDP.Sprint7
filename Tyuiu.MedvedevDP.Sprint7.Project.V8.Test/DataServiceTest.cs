using Tyuiu.MedvedevDP.Sprint7.Project.V8.Lib;

namespace Tyuiu.MedvedevDP.Sprint7.Project.V8.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestClass]
        public class DriverManagerTests
        {
            [TestMethod]
            public void TestAddDriver()
            {
                var driverManager = new DriverManager();
                var driver = new Driver
                {
                    TabNumber = "A-101",
                    LastName = "Соколов",
                    FirstName = "Дмитрий",
                    MiddleName = "Александрович",
                    BirthDate = new DateTime(1992, 5, 12),
                    Experience = 8,
                    Salary = 75000
                };
                driverManager.AddDriver(driver);
                Assert.AreEqual(1, driverManager.Drivers.Count);
            }

            [TestMethod]
            public void TestEditDriver()
            {
                var driverManager = new DriverManager();
                // исходные данные
                var driver = new Driver
                {
                    TabNumber = "B-220",
                    LastName = "Кузнецов",
                    FirstName = "Олег",
                    MiddleName = "Игоревич",
                    BirthDate = new DateTime(1988, 11, 3),
                    Experience = 12,
                    Salary = 82000
                };
                driverManager.AddDriver(driver);

                // новые данные
                var updatedDriver = new Driver
                {
                    TabNumber = "B-220",
                    LastName = "Кузнецов-Смирнов", // сменил фамилию
                    FirstName = "Олег",
                    MiddleName = "Игоревич",
                    BirthDate = new DateTime(1988, 11, 3),
                    Experience = 13, // обновился стаж
                    Salary = 95000   // повысили зарплату
                };

                driverManager.EditDriver(updatedDriver);

                Assert.AreEqual("Кузнецов-Смирнов", driverManager.Drivers[0].LastName);
                Assert.AreEqual(95000, driverManager.Drivers[0].Salary);
            }

            [TestMethod]
            public void TestDeleteDriver()
            {
                var driverManager = new DriverManager();
                var driver = new Driver
                {
                    TabNumber = "DEL-99",
                    LastName = "Временный",
                    FirstName = "Сотрудник",
                    MiddleName = "Тестович",
                    BirthDate = new DateTime(2000, 1, 1),
                    Experience = 1,
                    Salary = 45000
                };
                driverManager.AddDriver(driver);

                driverManager.DeleteDriver("DEL-99");

                Assert.AreEqual(0, driverManager.Drivers.Count);
            }

            [TestMethod]
            public void TestSearchDrivers()
            {
                var driverManager = new DriverManager();
                var driver1 = new Driver
                {
                    TabNumber = "K-001",
                    LastName = "Калинин",
                    FirstName = "Виктор",
                    MiddleName = "Петрович",
                    BirthDate = new DateTime(1975, 4, 20),
                    Experience = 25,
                    Salary = 120000
                };
                var driver2 = new Driver
                {
                    TabNumber = "K-002",
                    LastName = "Морозов",
                    FirstName = "Сергей",
                    MiddleName = "Викторович", // совпадение по имени отца первого водителя
                    BirthDate = new DateTime(1990, 8, 15),
                    Experience = 10,
                    Salary = 68000
                };
                driverManager.AddDriver(driver1);
                driverManager.AddDriver(driver2);

                var results = driverManager.SearchDrivers("Мороз");

                Assert.AreEqual(1, results.Count);
                Assert.AreEqual("Морозов", results[0].LastName);
            }

            [TestMethod]
            public void TestSortDriversBySalary()
            {
                var driverManager = new DriverManager();
                var driverLowSalary = new Driver
                {
                    TabNumber = "L-01",
                    LastName = "Новиков",
                    FirstName = "Андрей",
                    MiddleName = "С.",
                    Experience = 2,
                    Salary = 45000
                };
                var driverHighSalary = new Driver
                {
                    TabNumber = "H-99",
                    LastName = "Борисов",
                    FirstName = "Борис",
                    MiddleName = "Б.",
                    Experience = 20,
                    Salary = 150000
                };

                // добавляем сначала дорогого
                driverManager.AddDriver(driverHighSalary);
                driverManager.AddDriver(driverLowSalary);

                driverManager.SortDriversBySalary();

                // проверяем, что первый теперь тот, у кого зарплата меньше
                Assert.AreEqual(45000, driverManager.Drivers[0].Salary);
                Assert.AreEqual(150000, driverManager.Drivers[1].Salary);
            }

            [TestMethod]
            public void TestFilterDriversByExperience()
            {
                var driverManager = new DriverManager();
                var junior = new Driver
                {
                    TabNumber = "1",
                    LastName = "Юниоров",
                    Experience = 2,
                    Salary = 40000
                    ,
                    FirstName = "A",
                    MiddleName = "B",
                    BirthDate = DateTime.Now
                };
                var middle = new Driver
                {
                    TabNumber = "2",
                    LastName = "Мидлов",
                    Experience = 7,
                    Salary = 90000
                    ,
                    FirstName = "A",
                    MiddleName = "B",
                    BirthDate = DateTime.Now
                };
                var senior = new Driver
                {
                    TabNumber = "3",
                    LastName = "Сеньоров",
                    Experience = 15,
                    Salary = 140000
                    ,
                    FirstName = "A",
                    MiddleName = "B",
                    BirthDate = DateTime.Now
                };

                driverManager.AddDriver(junior);
                driverManager.AddDriver(middle);
                driverManager.AddDriver(senior);

                // фильтруем от 5 до 10 лет (должен попасть только "Мидлов")
                var results = driverManager.FilterDriversByExperience(5, 10);

                Assert.AreEqual(1, results.Count);
                Assert.AreEqual("Мидлов", results[0].LastName);
            }
        }
    }
}
