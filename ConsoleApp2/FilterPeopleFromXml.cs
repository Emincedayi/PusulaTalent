using System;
using System.Linq;
using System.Xml.Linq;
using System.Text.Json;
using System.Collections.Generic;

namespace InterviewSolutions
{
    public static class FilterPeopleFromXmlSolver
    {
        public static string FilterPeopleFromXml(string xmlData)
        {
            if (string.IsNullOrWhiteSpace(xmlData))
            {
                return JsonSerializer.Serialize(new
                {
                    Names = new List<string>(),
                    TotalSalary = 0,
                    AverageSalary = 0,
                    MaxSalary = 0,
                    Count = 0
                });
            }

            var doc = XDocument.Parse(xmlData);

            var people = doc.Descendants("Person")
                            .Select(p => new
                            {
                                Name = (string)p.Element("Name"),
                                Age = (int)p.Element("Age"),
                                Department = (string)p.Element("Department"),
                                Salary = (int)p.Element("Salary"),
                                HireDate = DateTime.Parse((string)p.Element("HireDate"))
                            })
                            .Where(p => p.Age > 30
                                        && p.Department == "IT"
                                        && p.Salary > 5000
                                        && p.HireDate < new DateTime(2019, 1, 1))
                            .OrderBy(p => p.Name)
                            .ToList();

            int totalSalary = people.Sum(p => p.Salary);
            double avgSalary = people.Any() ? people.Average(p => p.Salary) : 0;
            int maxSalary = people.Any() ? people.Max(p => p.Salary) : 0;
            int count = people.Count;

            var result = new
            {
                Names = people.Select(p => p.Name).ToList(),
                TotalSalary = totalSalary,
                AverageSalary = (int)avgSalary, // yuvarlama: örneklerde hep tam sayı
                MaxSalary = maxSalary,
                Count = count
            };

            return JsonSerializer.Serialize(result);
        }
    }
}
