using Faker;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;
using System.Diagnostics.Metrics;
using System.Text.Json;

namespace Mpicw
{
    class Program
    {
        static void Main(string[] args)
        {
            string[] formistancii = { "Станция", "Платформа", "Депо" };
            string[] tipipoezdov = { "Пассажирский", "Грузовой", "Коммерческий" };
            string[] nazvaniastanciy = { "Бульвар Рокоссовского", "Черкизовская", "Преображенская площадь", "Сокольники", "Красносельская", "Комсомольская", "Красные Ворота", "Чистые пруды", "Лубянка", "Охотный Ряд", "Библиотека имени Ленина", "Кропоткинская", "Парк культуры", "Фрунзенская", "Спортивная", "Воробьёвы горы", "Проспект Вернадского", "Юго-Западная", "Тропарёво", "Румянцево", "Саларьево", "Филатов", "Луг", "Прокшино", "Ольховая", "Коммунарка" };
            int i = 0, znach = 0, variant = 0;
            // Инициализация MPI.NET
            MPI.Environment.Run(ref args, comm =>
            {
                Stopwatch stopwatch = new Stopwatch();
                int rank = comm.Rank;      // Запись ранга процесса
                int size = comm.Size;      // Запись числа процессов
                // Процесс ранга 0 взаимодействует с консолью
                if (rank == 0)
                {
                    int flg = 0;
                    int flg1 = 0;
                    while (flg == 0)
                    {
                        Console.WriteLine("Введите число поездов");
                        try
                        {
                            i = Convert.ToInt32(Console.ReadLine());
                            flg = 1;
                            Console.WriteLine($"Будет добавлено {size * i} поездов");
                        }
                        catch (Exception)
                        {
                            Console.WriteLine("Некорректный ввод. Попробуйте ещё раз");
                        }
                    }
                    while (flg1 == 0)
                    {
                        Console.WriteLine("max стоянка (1) max время в пути (2)");
                        try
                        {
                            variant = Convert.ToInt32(Console.ReadLine());
                            flg1 = 1;
                        }
                        catch (Exception)
                        {
                            Console.WriteLine("Некорректный ввод. Попробуйте ещё раз");
                        }
                    }
                }
                // Рассылка значения i всем процессам и назначение процесс ранга 0 рассылателем (root)
                comm.Broadcast(ref i, 0);

                // Создание экземпляра класса DataBaseConnection
                using (var connection = new DataBaseConnection())
                {
                    // Создание базы процессом ранга 0, если она ещё не была создана
                    if (rank == 0)
                    {
                        int a = 0;
                        bool Flag = false;
                        while (Flag == false)
                        {
                            Console.WriteLine("Если требуется пересоздать бд, то введите 1");
                            try
                            {
                                a = Convert.ToInt32(Console.ReadLine());
                                Flag = true;
                            }
                            catch (Exception)
                            {
                                Console.WriteLine("Некорректный ввод. Попробуйте ещё раз");
                            }
                        }
                        if (a == 1)
                        {
                            connection.Database.EnsureDeleted();
                            Console.WriteLine("Предыдущая БД была удалена");
                        }
                        connection.Database.EnsureCreated();
                        stopwatch.Start();  // Запуск таймера
                        Console.WriteLine("Таймер запущен");
                        Console.WriteLine("{0,9}Название станции {0,8}Номер поезда {0,11}Стоянка {0,6}Время в пути", ' ');
                    }
                    // Функция формирует барьер, и ни один процесс в коммуникаторе не может преодолеть барьер,
                    // пока все они не вызовут функцию
                    comm.Barrier();
                    Random rand = new Random();

                    // Добавление данных в таблицу
                    for (int j = 0; j < i; j++)
                    {
                        var poezd = new Poezd
                        {
                            NomerPoezda = j + 100000 * rank,

                            // Генерирование случайных данных
                            TipPoezda = tipipoezdov[rand.Next(0, formistancii.Length)],
                            ColichestvoVagonov = RandomNumber.Next(5, 10)
                        };
                        connection.Poezda.Add(poezd);
                        var stancia = new Stancia
                        {
                            // Генерирование случайных данных
                            PloshyadStancii = RandomNumber.Next(10000, 250000),
                            NazvanieStancii = nazvaniastanciy[rand.Next(0, nazvaniastanciy.Length)],
                            FormaStancii = formistancii[rand.Next(0, formistancii.Length)]
                        };
                        connection.Stancii.Add(stancia);
                        var raspisaniya = new Raspisanie
                        {
                            // Взятие данных из двух других таблиц

                            Stancia = stancia,
                            Poezd = poezd,
                            // Генерирование случайных данных
                            Stoyanka = RandomNumber.Next(10, 100),
                            VremiaVPuti = RandomNumber.Next(100, 1000)

                        };
                        connection.Raspisaniya.Add(raspisaniya);
                    }
                    // Сохранение изменений в бд
                    connection.SaveChanges();
                    comm.Barrier();
                    if (variant == 1)
                    {
                        if (rank == 0)
                        {
                            // Запрос на получение части бд
                            var raspisaniya1 = connection.Raspisaniya
                        .Include(u => u.Poezd)
                        .Include(u => u.Stancia)
                        .OrderBy(x => x.Stoyanka)
                        .ToList();

                            // Поиск наибольшего значения в этой части
                            foreach (var raspisanie in raspisaniya1)
                            {
                                Console.WriteLine("{0,25}{1,15} номер{2,15} мин{3,15} мин", raspisanie.Stancia.NazvanieStancii, raspisanie.Poezd.NomerPoezda, raspisanie.Stoyanka, raspisanie.VremiaVPuti);
                                if (znach < raspisanie.Stoyanka)
                                    znach = raspisanie.Stoyanka;
                            }
                            stopwatch.Start();
                            Console.WriteLine("Прошло времени:" + stopwatch.ElapsedMilliseconds);
                        }
                    }
                    else if (variant == 2)
                    {
                        if (rank == 0)
                        {
                            // Запрос на получение части бд
                            var raspisaniya1 = connection.Raspisaniya
                        .Include(u => u.Poezd)
                        .Include(u => u.Stancia)
                        .OrderBy(x => x.VremiaVPuti)
                        .ToList();

                            // Поиск наибольшего значения в этой части
                            foreach (var raspisanie in raspisaniya1)
                            {
                                Console.WriteLine("{0,25}{1,15} номер{2,15} мин{3,15} мин", raspisanie.Stancia.NazvanieStancii, raspisanie.Poezd.NomerPoezda, raspisanie.Stoyanka, raspisanie.VremiaVPuti);
                                if (znach < raspisanie.VremiaVPuti)
                                    znach = raspisanie.VremiaVPuti;
                            }
                            stopwatch.Start();
                            Console.WriteLine("Прошло времени:" + stopwatch.ElapsedMilliseconds);
                        }
                    }
                }
            });
        }
    }
}