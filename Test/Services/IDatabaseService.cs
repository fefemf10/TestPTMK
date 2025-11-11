using System;
using System.Collections.Generic;
using System.Text;
using Test.Models;

namespace Test.Services
{
    public interface IDatabaseService
    {
        public Task EnsureDatabaseCreated();
        public Task<int> CreateEmployee(Employee employee);
        public Task<int> CreateEmployeesBatch(List<Employee> employees);
        public Task<List<Employee>> GetAllEmployees();
        public Task<List<Employee>> GetMaleEmployeesWithFSurname();
        public Task<TimeSpan> MeasureQueryPerformance();
        public Task CreateIndexesForOptimization();
    }
}
