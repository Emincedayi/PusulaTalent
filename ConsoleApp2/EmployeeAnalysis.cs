using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
// kodlarımda yorum satırı ile acıklama yaptım hangi kısım ne işe yaradıgını anladıgımı gosterme amaclı
public static class EmployeeAnalysis
{
    public static string FilterEmployees(IEnumerable<(string Name, int Age, string Department, decimal Salary, DateTime HireDate)> employees)
    //yukarıdaki kodda IEnumerable türünde tuple listesi vardır name age gibi değerler bulunmaktadır
    {
        var filtered = employees // buradaki kısımda if else gibideğil de where kullanılarak filitreleme yaptım
            .Where(e => e.Age >= 25 && e.Age <= 40)
            .Where(e => e.Department == "IT" || e.Department == "Finance")
            .Where(e => e.Salary >= 5000 && e.Salary <= 9000)
           .Where(e => e.HireDate >= new DateTime(2017, 1, 1))
            .ToList();

        var names = filtered
            .Select(e => e.Name)
            .OrderByDescending(n => n.Length) // önce uzunluğa göre sıralanıyor
            .ThenBy(n => n)                   // sonra alfabetik sıraya konuluyor
            .ToList();
         // asagıdaki kısımda da if else yerine ternary operator kullanılarak islem yapıldı
        decimal total = filtered.Any() ? filtered.Sum(e => e.Salary) : 0;
        decimal avg = filtered.Any() ? Math.Round(filtered.Average(e => e.Salary), 2) : 0;
        decimal min = filtered.Any() ? filtered.Min(e => e.Salary) : 0;
        decimal max = filtered.Any() ? filtered.Max(e => e.Salary) : 0;
        int count = filtered.Count;

        var result = new
        {
            Names = names,
            TotalSalary = total,
            AverageSalary = avg,
            MinSalary = min,    //bu kısım da new kullanarak obje olusturuluyor ve alttaki kısımda da result basılıyor
            MaxSalary = max,
            Count = count
        };

        return JsonSerializer.Serialize(result);
    }
}
