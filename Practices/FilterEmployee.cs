using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Practices
{
    public static class FilterEmployee 
    {
        public static string FilterEmployees(IEnumerable<(string Name,int Age,string Department,decimal Salary,DateTime HireDate)> employees)
        {
            //eger employees null ise boş bir liste oluştur,değilse ToList() ile dönüştür
            var list = employees?.ToList()
                ?? new List<(string Name, int Age, string Department, decimal Salary, DateTime HireDate)> ();         

            //filtreleme işlemlerini uyguluyoruz
            var filtered = list
                //yaş filtresi 25-40
                .Where(e => e.Age >= 25 && e.Age <= 40)
                //departman filtresi sadece IT ve Finance
                .Where(e => e.Department == "IT" || e.Department == "Finance")
                //maaş filtresi 5000-9000
                .Where(e => e.Salary >= 5000m && e.Salary <= 9000m)
                //işe giriş tarihi 
                .Where(e => e.HireDate >= new DateTime(2017, 1, 1))
                //sonucu listeye döndür
                .ToList();

            //filtrelenmiş çalışanların isimlerini işle ve sırala
            var names = filtered.Select(e => e.Name)
                //önce isme göre uzunluk
                .OrderByDescending(n => n?.Length ?? 0)
                //sonra da aynı uzunluktaki isimleri alfabetik olarak artan sırada
                .ThenBy(n => n)
                .ToList();

            //toplam maaş hesaplıyoruz
            decimal total = filtered.Sum(e => e.Salary);

            //çalışan sayısını al 
            int count = filtered.Count;

            //ortalama maaş hesapla (eğer çalışan varsa)
           // Math.Round ile 2 ondalık basamağa yuvarla, MidpointRounding.AwayFromZero ile 0.5'i yukarı yuvarla
            decimal avg = count > 0 ? Math.Round(total / count, 2, MidpointRounding.AwayFromZero) : 0m;

            //en düşük maaşı bul(eger çalışan varsa)
            decimal min = count > 0 ? filtered.Min(e => e.Salary) : 0m;

            //en yüksek maaşı bul (eger calısan varsa)
            decimal max = count > 0 ? filtered.Max(e => e.Salary) : 0m;

            //sonuç nesnesini oluştur
            //anonymous type 
            var result = new
            {
                Names = names, //sıralanmış isim listesi
                TotalSalary = total, // toplam maaş
                AverageSalary = avg, //ortalama maaş
                MinSalary = min, //en düşük maaş
                MaxSalary = max, //en yüksek maaş
                Count = count, //filtrelenen çalışan sayısı
            };

            //sonucu JSON formatında döndür

            return JsonSerializer.Serialize(result, new JsonSerializerOptions
            {
                Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            });
        }
    }
}
