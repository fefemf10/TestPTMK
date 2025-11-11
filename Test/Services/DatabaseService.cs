using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using Test.Data;
using Test.Models;

namespace Test.Services
{
    public class DatabaseService : IDatabaseService, IDisposable
    {
        private readonly ApplicationDbContext db;
        private readonly ILogger<DatabaseService> logger;

        public DatabaseService(ApplicationDbContext db, ILogger<DatabaseService> logger)
        {
            this.db = db;
            this.logger = logger;
        }

        public async Task EnsureDatabaseCreated()
        {
            bool f = db.Database.EnsureCreated();
        }

        public async Task<int> CreateEmployee(Employee employee)
        {
            db.Employees.Add(employee);
            return await db.SaveChangesAsync();
        }

        public async Task<int> CreateEmployeesBatch(List<Employee> employees)
        {
            await db.Employees.AddRangeAsync(employees);
            return await db.SaveChangesAsync();
        }

        public async Task<List<Employee>> GetAllEmployees()
        {
            return await db.Employees
                .AsNoTracking()
                .OrderBy(e => e.FullName)
                .ToListAsync();
        }

        public async Task<List<Employee>> GetMaleEmployeesWithFSurname()
        {
            return await db.Employees
                .Where(e => e.Gender == "Мужской" && e.FullName.StartsWith("F"))
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<TimeSpan> MeasureQueryPerformance()
        {
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();

            var result = await GetMaleEmployeesWithFSurname();

            stopwatch.Stop();
            logger.LogInformation($"Запрос нашел {result.Count} сотрудников за {stopwatch.ElapsedMilliseconds} мс");

            return stopwatch.Elapsed;
        }

        public async Task CreateIndexesForOptimization()
        {
            try
            {
                var sql = @"
                CREATE INDEX IF NOT EXISTS ix_employees_gender_firstname_char 
                ON employees (gender, (LEFT(full_name, 1))) 
                WHERE gender = 'Мужской' AND LEFT(full_name, 1) = 'F'";

                await db.Database.ExecuteSqlRawAsync(sql);
                logger.LogInformation("Индекс для оптимизации создан");
            }
            catch (Exception ex)
            {
                logger.LogWarning($"Невозможно создать индекс: {ex.Message}");
            }
        }

        public void Dispose()
        {
            db?.Dispose();
        }
    }
}