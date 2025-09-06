using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Practices
{
    public static class PeopleFromXml
    {
        public static string FilterPeopleFromXml(string xmlData)
        {
            //önce giriş kontrolü
            //Xml verisi boş,null veya sadece boşluk karakterlerinden oluşuyorsa boş bir sonuç nesnesi döndür
            if (string.IsNullOrWhiteSpace(xmlData))
                return JsonSerializer.Serialize(new
                {
                    Names = Array.Empty<string>(),
                    TotalSalary = 0m,
                    AverageSalary = 0m,
                    MaxSalary = 0m,
                    Count = 0
                });

            //xml parse ediyoruz kök altında <Person> elemanlarını okuyacagız
            //xml stringini XDocument nesnesine çevir
            //bu xml verilerini programatik olarak işleyebilmeyi sağlar
            var doc= XDocument.Parse(xmlData);

            //xmlden person nesnelerini çıkar
            //kök elementin altındaki tüm person elementlerini bul
            //her person için gerekli alanları çıkar

            var people = doc.Root?
                .Elements("Person")
                .Select(p => new
                {
                    //person/name elementinin değeri yoksa boş string
                    Name = (string?)p.Element("Name") ?? "",

                    //person/age elementinin integer degeri yoksa 0
                    Age = (int?)p.Element("Age") ?? 0,

                    //person/department elementinin değeri, yoksa boş string
                    Department = (string?)p.Element("Department") ?? "",

                    //person/salary elementinin decimal değeri, yoksa 0
                    Salary = (decimal?)p.Element("Salary") ?? 0m,

                    //person/hiredate elementini datetime'a çevir
                    //parse edilemezse DateTime.MinValue kullan

                    HireDate = DateTime.TryParse((string?)p.Element("HireDate"), out var dt) ? dt : DateTime.MinValue
                })
                ?? Enumerable.Empty<dynamic>(); //kök null ise boş collection döndür

            //filtreleme kriterlerini tanımla
            //2019dan önce işe alınanları bulmak için kesim tarihi
            var cutoff = new DateTime(2019, 1, 1);

            //filtreleme ve sıralama 
            //belirli kriterleri karşılayan kişileri filtrele ve isimlerine göre sırala
            var filtered = people
            .Where(x =>
                x.Age > 30 &&              //yaşı 30'dan büyük
                x.Department == "IT" &&    //departmanı IT
                x.Salary > 5000m &&        //maaşı 5000'den fazla
                x.HireDate < cutoff)       //2019'dan önce işe alınmış
            .OrderBy(x => x.Name)          //isimlerine göre alfabetik sırala
            .ToList();                      //sonucu listeye çevirir

            //isimler listesini çıkar
            //filtrelenmiş kişilerin sadece isimlerini içeren liste oluştur
            var names = filtered.Select(x => (string)x.Name).ToList();

            //tüm filtrelenmiş kişilerin maaşlarının toplamı
            decimal total = filtered.Sum(x => (decimal)x.Salary);

            //filtrelenmiş kişi sayısı
            int count = filtered.Count;

            //ortalama maaş = toplam maaş/ kişi sayısı (0 kişi varsa 0)
            //math.round ile 2 ondalik basamağa yuvarla, .5 durumunda yukarı yuvarla
            decimal avg = count > 0 ? Math.Round(total / count, 2, MidpointRounding.AwayFromZero) : 0m;

            //en yüksek maaş 
            //kişi yoksa 0
            decimal max = count > 0 ? filtered.Max(x => (decimal)x.Salary) : 0m;

            //sonuç nesnesini oluştur
            //tüm hesaplanan değerleri içeren anonim bir nesne oluştur
            var result = new
            {
                Names = names, //filtrelenmiş kişilerin isimleri
                TotalSalary = total, //toplam maaş
                AverageSalary = avg, //ortalama maaş
                MaxSalary = max,  //maksimum maaş
                Count = count // kişi sayısı
            };

            //sonuç nesnesini JSON string formatına çevir ve döndür
            return JsonSerializer.Serialize(result, new JsonSerializerOptions
            {
                Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            });
        }
    }
}
