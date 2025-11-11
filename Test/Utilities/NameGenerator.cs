using System;
using System.Collections.Generic;
using System.Text;
using Test.Models;

namespace Test.Utilities
{
    public class NameGenerator
    {
        private static readonly string[] FirstNames =
        {
            "John", "Michael", "Robert", "David", "William", "Richard", "Thomas", "Charles", "Christopher", "Daniel",
            "Matthew", "Anthony", "Donald", "Mark", "Paul", "Steven", "Andrew", "Kenneth", "Joshua", "Kevin",
            "Brian", "George", "Edward", "Ronald", "Timothy", "Jason", "Jeffrey", "Ryan", "Jacob", "Gary",
            "Nicholas", "Eric", "Jonathan", "Stephen", "Larry", "Justin", "Scott", "Brandon", "Benjamin", "Samuel"
        };

        private static readonly string[] LastNames =
        {
            "Smith", "Johnson", "Williams", "Brown", "Jones", "Garcia", "Miller", "Davis", "Rodriguez", "Martinez",
            "Hernandez", "Lopez", "Gonzalez", "Wilson", "Anderson", "Thomas", "Taylor", "Moore", "Jackson", "Martin",
            "Lee", "Perez", "Thompson", "White", "Harris", "Sanchez", "Clark", "Ramirez", "Lewis", "Robinson",
            "Walker", "Young", "Allen", "King", "Wright", "Scott", "Torres", "Nguyen", "Hill", "Flores",
            "Fomin", "Fedorov", "Fisher", "Fletcher", "Ford", "Foster", "Fox", "Franklin", "Freeman", "Fuller"
        };

        private static readonly Random Random = new();

        public static Employee GenerateEmployee(bool forceMaleWithF = false)
        {
            string lastName;
            string firstName;
            string gender;

            if (forceMaleWithF)
            {
                lastName = "F" + LastNames[Random.Next(LastNames.Length)][1..];
                gender = "Мужской";
            }
            else
            {
                lastName = LastNames[Random.Next(LastNames.Length)];
                gender = Random.Next(2) == 0 ? "Мужской" : "Женский";
            }

            firstName = FirstNames[Random.Next(FirstNames.Length)];

            var birthDate = DateTime.Now.AddYears(-Random.Next(18, 66)).AddDays(-Random.Next(365));

            return new Employee
            {
                FullName = $"{lastName} {firstName}",
                BirthDate = birthDate,
                Gender = gender
            };
        }

        public static List<Employee> GenerateEmployees(int count, bool forceMaleWithF = false)
        {
            var employees = new List<Employee>(count);
            for (int i = 0; i < count; i++)
            {
                employees.Add(GenerateEmployee(forceMaleWithF));
            }
            return employees;
        }
    }
}
