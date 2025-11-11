using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Test.Data;
using Test.Models;
using Test.Services;
using Test.Utilities;

namespace EmployeeManagement;

class Program
{
    private static ServiceProvider? serviceProvider;
    private static IConfiguration? configuration;

    static async Task Main(string[] args)
    {
        configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false)
            .Build();

        var services = new ServiceCollection();
        ConfigureServices(services);
        serviceProvider = services.BuildServiceProvider();

        try
        {
            if (args.Length == 0)
            {
                ShowHelp();
                return;
            }

            var mode = args[0];
            await ExecuteMode(mode, args);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
        finally
        {
            serviceProvider?.Dispose();
        }
    }

    private static void ConfigureServices(ServiceCollection services)
    {
        services.AddSingleton<IConfiguration>(configuration);
        services.AddDbContext<ApplicationDbContext>();

        services.AddScoped<IDatabaseService, DatabaseService>();

        services.AddLogging(builder =>
        {
            builder.AddConsole();
            builder.SetMinimumLevel(LogLevel.Information);
        });
    }

    private static async Task ExecuteMode(string mode, string[] args)
    {
        using var scope = serviceProvider!.CreateScope();
        var dbService = scope.ServiceProvider.GetRequiredService<IDatabaseService>();

        switch (mode)
        {
            case "1":
                await CreateTable(dbService);
                break;
            case "2":
                await CreateEmployee(dbService, args);
                break;
            case "3":
                await ShowAllEmployees(dbService);
                break;
            case "4":
                await GenerateTestData(dbService);
                break;
            case "5":
                await MeasurePerformance(dbService);
                break;
            case "6":
                await OptimizeAndMeasure(dbService);
                break;
            default:
                ShowHelp();
                break;
        }
    }

    private static async Task CreateTable(IDatabaseService dbService)
    {
        await dbService.EnsureDatabaseCreated();
        Console.WriteLine("Таблицы успешно созданны");
    }

    private static async Task CreateEmployee(IDatabaseService dbService, string[] args)
    {
        if (args.Length != 4)
        {
            Console.WriteLine("Использование: \"ФИО\" dd-MM-yyyy Пол");
            Console.WriteLine("Пример: \"Ivanov Petr Sergeevich\" 12-07-2009 Мужской");
            return;
        }

        if (!DateTime.TryParseExact(args[2],"dd-MM-yyyy", null, System.Globalization.DateTimeStyles.None, out var birthDate))
        {
            Console.WriteLine("Не верный формат даты. Use dd-MM-yyyy");
            return;
        }

        var employee = new Employee
        {
            FullName = args[1],
            BirthDate = birthDate,
            Gender = args[3]
        };

        var result = await dbService.CreateEmployee(employee);
    }

    private static async Task ShowAllEmployees(IDatabaseService dbService)
    {
        var employees = await dbService.GetAllEmployees();

        var uniqueEmployees = employees
            .GroupBy(e => new { e.FullName, e.BirthDate })
            .Select(g => g.First())
            .OrderBy(e => e.FullName)
            .ToList();

        Console.WriteLine($"Найдено {uniqueEmployees.Count} уникальных работников:");
        Console.WriteLine("ФИО | Дата рождения | Пол | Возраст");
        Console.WriteLine(new string('-', 50));

        foreach (var emp in uniqueEmployees)
        {
            Console.WriteLine($"{emp.FullName} | {emp.BirthDate:dd-MM-yyyy} | {emp.Gender} | {emp.CalculateAge()} лет");
        }
    }

    private static async Task GenerateTestData(IDatabaseService dbService)
    {

        const int batchSize = 1000;
        const int totalRecords = 1000000;

        for (int i = 0; i < totalRecords; i += batchSize)
        {
            var currentBatchSize = Math.Min(batchSize, totalRecords - i);
            var employees = NameGenerator.GenerateEmployees(currentBatchSize);

            await dbService.CreateEmployeesBatch(employees);
        }

        var fEmployees = NameGenerator.GenerateEmployees(100, forceMaleWithF: true);
        await dbService.CreateEmployeesBatch(fEmployees);
    }

    private static async Task MeasurePerformance(IDatabaseService dbService)
    {
        await dbService.MeasureQueryPerformance();
    }

    private static async Task OptimizeAndMeasure(IDatabaseService dbService)
    {
        var timeBefore = await dbService.MeasureQueryPerformance();

        await dbService.CreateIndexesForOptimization();

        var timeAfter = await dbService.MeasureQueryPerformance();

        Console.WriteLine($"Результаты:");
        Console.WriteLine($"До оптимизации: {timeBefore.TotalMilliseconds} ms");
        Console.WriteLine($"После оптимизации: {timeAfter.TotalMilliseconds} ms");
        Console.WriteLine($"Улучшение: {((timeBefore - timeAfter).TotalMilliseconds / timeBefore.TotalMilliseconds * 100):F2}% быстрее");
    }

    private static void ShowHelp()
    {
        Console.WriteLine("Использование Test <режим> [аргументы]");
        Console.WriteLine();
        Console.WriteLine("Режимы:");
        Console.WriteLine("  1 - Создать таблицы БД");
        Console.WriteLine("  2 - ФИО dd-MM-yyyy Пол");
        Console.WriteLine("  3 - Показать всех работников (уникальные по ФИО + Дата рождения)");
        Console.WriteLine("  4 - Сгенерировать тестовые данные (1,000,000 + 100 мужчин с фамилией начинающейся на F)");
        Console.WriteLine("  5 - Засечь время выполнения запроса");
        Console.WriteLine("  6 - Оптимизировать и засечь время запроса");
    }
}