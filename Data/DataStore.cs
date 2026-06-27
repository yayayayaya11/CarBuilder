using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using CarBuilder.Models;

namespace CarBuilder.Data
{
    // ВАЖНОЕ ИСКЛЮЧЕНИЕ из правила "всё только в памяти": список
    // пользователей (Users) дополнительно сохраняется в файл users.json
    // рядом с программой - чтобы зарегистрированный пользователь не
    // "пропадал" после перезапуска приложения. Остальные данные
    // (каталоги частей, сборки) как и раньше хранятся только в памяти.
    public static class DataStore
    {
        // Путь к файлу с пользователями - рядом с .exe приложения
        private static readonly string UsersFilePath =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "users.json");

        // ----- Пользователи -----
        // Свойство сделано с private set, чтобы метод LoadUsersFromDisk()
        // мог подменить весь список на ранее сохранённый.
        public static List<User> Users { get; private set; } = new()
        {
            new User { Id = 1, Username = "test", Password = "test", FullName = "Тестовый Пользователь" }
        };

        public static User? CurrentUser { get; set; }

        // ----- Каталог кузовов -----
        // У каждого кузова заранее указано, какие двигатели (по Id) с ним совместимы.
        public static List<CarBody> Bodies { get; } = new()
        {
            new CarBody { Id = 1, Name = "Седан",       WeightKg = 1400, Price = 900000,  CompatibleEngineIds = new List<int> { 1, 2, 3 } },
            new CarBody { Id = 2, Name = "Внедорожник", WeightKg = 2000, Price = 1500000, CompatibleEngineIds = new List<int> { 2, 3, 4 } },
            new CarBody { Id = 3, Name = "Хэтчбек",     WeightKg = 1200, Price = 750000,  CompatibleEngineIds = new List<int> { 1, 2 } },
            new CarBody { Id = 4, Name = "Купе",        WeightKg = 1350, Price = 1100000, CompatibleEngineIds = new List<int> { 3, 4 } },
        };

        // ----- Каталог двигателей -----
        public static List<Engine> Engines { get; } = new()
        {
            new Engine { Id = 1, Name = "1.6 л",  HorsePower = 110, FuelType = "Бензин",  Price = 150000 },
            new Engine { Id = 2, Name = "2.0 л",  HorsePower = 150, FuelType = "Бензин",  Price = 220000 },
            new Engine { Id = 3, Name = "2.0 л TDI", HorsePower = 190, FuelType = "Дизель", Price = 280000 },
            new Engine { Id = 4, Name = "3.0 л V6", HorsePower = 280, FuelType = "Бензин", Price = 450000 },
        };

        // ----- Каталог трансмиссий (совместимы со всеми кузовами - для простоты без ограничений) -----
        public static List<Transmission> Transmissions { get; } = new()
        {
            new Transmission { Id = 1, Name = "Механическая",    Price = 0 },
            new Transmission { Id = 2, Name = "Автоматическая",  Price = 80000 },
            new Transmission { Id = 3, Name = "Вариатор (CVT)",  Price = 60000 },
        };

        // ----- Каталог цветов -----
        public static List<CarColor> Colors { get; } = new()
        {
            new CarColor { Id = 1, Name = "Белый",       Price = 0 },
            new CarColor { Id = 2, Name = "Чёрный",      Price = 15000 },
            new CarColor { Id = 3, Name = "Красный",     Price = 25000 },
            new CarColor { Id = 4, Name = "Синий металлик", Price = 30000 },
        };

        // ----- Сохранённые сборки всех пользователей -----
        public static List<CarBuild> Builds { get; } = new();

        // Статический конструктор - выполняется автоматически один раз,
        // при первом обращении к классу DataStore. Здесь пытаемся
        // подгрузить ранее сохранённых пользователей с диска.
        static DataStore()
        {
            LoadUsersFromDisk();
        }

        // Читает файл users.json и восстанавливает список пользователей
        // таким, каким он был при прошлом запуске. Если файла нет
        // (самый первый запуск) или он повреждён - остаёмся с тестовым
        // пользователем "test", заданным выше.
        private static void LoadUsersFromDisk()
        {
            try
            {
                if (!File.Exists(UsersFilePath))
                {
                    return;
                }

                string json = File.ReadAllText(UsersFilePath);
                var savedUsers = JsonSerializer.Deserialize<List<User>>(json);

                if (savedUsers != null && savedUsers.Count > 0)
                {
                    Users = savedUsers;
                }
            }
            catch
            {
                // Файл повреждён или недоступен - не страшно, продолжаем
                // работать с тестовым пользователем, приложение не упадёт.
            }
        }

        // Сохраняет текущий список пользователей в файл users.json.
        // Вызывается сразу после регистрации нового пользователя
        // (см. LoginWindow.xaml.cs), чтобы он "пережил" перезапуск программы.
        public static void SaveUsersToDisk()
        {
            try
            {
                string json = JsonSerializer.Serialize(Users, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(UsersFilePath, json);
            }
            catch
            {
                // Не получилось сохранить (например, нет прав на запись) -
                // текущая сессия всё равно продолжит работать нормально.
            }
        }

        public static int GetNextUserId() => Users.Count == 0 ? 1 : Users.Max(u => u.Id) + 1;
        public static int GetNextBuildId() => Builds.Count == 0 ? 1 : Builds.Max(b => b.Id) + 1;

        // Возвращает список двигателей, совместимых с указанным кузовом
        public static List<Engine> GetCompatibleEngines(CarBody body)
        {
            return Engines.Where(e => body.CompatibleEngineIds.Contains(e.Id)).ToList();
        }
    }
}

