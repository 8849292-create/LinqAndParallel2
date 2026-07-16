using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LinqAndParallel2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            Console.WriteLine("====== завдання 1 ======\n");
            string[] land1 = { "USA", "Canada", "Mexico", "Brazil", "Argentina", "USA" };
            string[] land2 = { "Canada", "Brazil", "Chile", "Peru", "Ukraine" };

            //Получить разницу двух массивов
            var diff = land1.Except(land2);
            Console.WriteLine($"Pазницa массивов (land1 -land2): {string.Join(", ", diff)}");

            //Получить сечение массивов
            var intersect = land1.Intersect(land2);
            Console.WriteLine($"Cечение массивов двух массивов: {string.Join(", ", intersect)}");

            //Получить объединение массивов(элементы обоих массивов без дубликатов);
            var union = land1.Union(land2);
            Console.WriteLine($"Oбъединение массивов(без дубликатов): {string.Join(", ", union)}");

            //Получить содержимое первого массива без повторений
            var distinct = land1.Distinct();
            Console.WriteLine($"Первый массив без повторений: {string.Join(", ", distinct)}");
            Console.WriteLine(new string('-', 50));
            //================================================

            Console.WriteLine("\n====== завдання 2 ======\n");
            var device1 = new[] 
            {
                new Device {Name = "Camera", Company = "Nicon", Price = 5000},
                new Device {Name = "Phone-Y", Company = "Nokia", Price = 2000},
                new Device {Name = "Laptop PW", Company = "Dell", Price =20000},
            };
            var device2 = new[]
            {
                new Device {Name = "Laptop XS", Company = "Dell",Price = 15000},
                new Device {Name = "Phone-X",Company = "Apple",Price =3000 },
                new Device {Name = "Camera-L", Company = "Canon", Price =4000 }
            };

            var company1 = device1.Select(d => d.Company);
            var company2 = device2.Select(d => d.Company);

            //Різниця масивів;
            var diffDev = company1.Except(company2);
            Console.WriteLine($"Різниця масивів (по виробнику): {string.Join(", ", diffDev)}");

            //Перетин масивів;
            var intersectDev = company1.Intersect(company2);
            Console.WriteLine($"Перетин масивів(по виробнику): {string.Join(", ", intersectDev)}");

            //Об'єднання масивів.
            var unionDev = company1.Union(company2);
            Console.WriteLine($"Об'єднання масивів (по виробнику): {string.Join(", ", unionDev)}");
            Console.WriteLine(new string('-', 50));
            //================================================

            Console.WriteLine("\n====== завдання 3 ======\n");

            var phones = new List<Phone>
            {
                new Phone{Name = "IPhone 13", Company = "Apple", Price = 900,  Year = new DateTime(2021,9,14)},
                new Phone{Name = "Galaxy S22", Company = "Samsung", Price = 800,  Year = new DateTime(2022,10,15)},
                new Phone{Name = "Pixel 6", Company = "Google", Price = 700,  Year = new DateTime(2023, 10, 19)},
                new Phone{Name = "IPhone 12", Company = "Apple", Price = 600,  Year = new DateTime(2020, 10, 23)},
                new Phone{Name = "Galaxy S22", Company = "Apple", Price = 350,  Year = new DateTime(2024, 1, 14)},
                new Phone{Name = "Mi 11", Company = "Xiaomi", Price = 200,  Year = new DateTime(2025,6,3)},
                new Phone{Name = "OnePlus 9", Company = "OnePlus", Price = 500, Year = new DateTime(2019, 3, 23) },
                new Phone{Name = "Plus 9", Company = "lus", Price = 400, Year = new DateTime(2018, 7, 20) },
            };

            Console.WriteLine($"Исходный список: {string.Join(", ", phones)}");
            //Порахуйте кількість телефонів;
            int totalCount = (from p in phones select p).Count();
            Console.WriteLine($"\nВсего телефонов:  {totalCount}");

            //Порахуйте кількість телефонів із ціною більше 100;
            int over100 = (
                from p in phones
                where p.Price > 100
                select p).Count();
            Console.WriteLine($"Телефонов дороже 100$:  {over100}");

            //Порахуйте кількість телефонів із ціною в діапазоні від 400 до 700;
            int range400 = ( from p in phones
                             where p.Price>=400 && p.Price <=700
                             select p).Count();
            Console.WriteLine($"Телефонов в диапазоне 400 - 700$:  {range400}");

            //Порахуйте кількість телефонів конкретного виробника;
            string targetCompany = "Apple";
            int apleCount = ( from p in phones
                              where p.Company.Equals(targetCompany,StringComparison.OrdinalIgnoreCase)
                              select p).Count();
            Console.WriteLine($"Телефонов конкретного производителя (Apple): {apleCount}");

            //телефон Min /Max ціною;
            Phone phoneMin = phones.MinBy(p => p.Price);
            Phone phoneMax = phones.MaxBy(p => p.Price);
            Console.WriteLine($"\nДешевый Телефон: {phoneMin}");
            Console.WriteLine($"Дорогой Телефон: {phoneMax}");

            //Відобразіть інформацію про найстаріший і найсвіжіший телефон;
            Phone phoneOld = phones.MinBy(p => p.Year);
            Phone phoneNew = phones.MaxBy(p => p.Year);
            Console.WriteLine($"\nСтарый Телефон: {phoneOld}");
            Console.WriteLine($"Новый Телефон: {phoneNew}");

            //Знайдіть середню ціну телефону.
            decimal averagePhone = (decimal)phones.Average(p => p.Price);
            Console.WriteLine($"Средняя цена: {averagePhone}");
            Console.WriteLine(new string('-', 50));
            //================================================

            Console.WriteLine("\n====== завдання 4 (Топ-5, топ-3) ======\n");

            //Відобразіть п'ять найдорожчих і найдешевших телефонів;
            var top5Phone = (from p in phones
                             orderby p.Price descending
                             select p)
                             .Take(5)
                             .ToList();
            Console.WriteLine("top-5 дорогих телефонов:");
            top5Phone.ForEach(p => Console.Write(p));

            //найдешевших телефонів
            var top5PhoneOld = (from p in phones
                             orderby p.Price ascending
                             select p)
                             .Take(5)
                             .ToList();
            Console.WriteLine("\n\ntop-5 дешевых телефонов:");
            top5PhoneOld.ForEach(p => Console.Write(p));

            //Відобразіть три найстаріші і найновіші телефони.
            var top3Phone = (from p in phones
                             orderby p.Year
                             select p)
                             .Take(3)
                             .ToList();
            Console.WriteLine("\n\ntop-3 старых телефонов:");
            top3Phone.ForEach(p => Console.Write(p));

            var top3PhoneNew = (from p in phones
                                orderby p.Year descending
                                select p)
                                .Take(3)
                                .ToList();
            Console.WriteLine("\n\ntop-3 новых телефонов:");
            top3PhoneNew.ForEach(p => Console.Write(p));

            Console.WriteLine();
            Console.WriteLine(new string('-', 50));
            //================================================

            Console.WriteLine("\n====== завдання 5 (Статистика:производителям, моделям, годам)======\n");
            var byCompany = (from p in phones
                             group p by p.Company into g
                             select new { Company = g.Key, Count = g.Count() })
                             .OrderByDescending(x=>x.Count);
            Console.WriteLine("Статистика: производителям :");
            foreach(var it in byCompany)
            {
                Console.WriteLine($"{it.Company, -10} - {it.Count}");
            }
            Console.WriteLine();

            //---моделям
            var byName = (from p in phones
                             group p by p.Name into g
                             select new { Name = g.Key, Count = g.Count() })
                             .OrderByDescending(x => x.Count);
            Console.WriteLine("Статистика: моделям :");
            foreach (var it in byName)
            {
                Console.WriteLine($"{it.Name, -10} - {it.Count}");
            }
            Console.WriteLine();

            //---годам
            var byYears = (from p in phones
                          group p by p.Year into g
                          select new { Year = g.Key, Count = g.Count() })
                             .OrderByDescending(x => x.Count);
            Console.WriteLine("Статистика: годам :");
            foreach (var it in byYears)
            {
                Console.WriteLine($"{it.Year} - {it.Count}");
            }
            Console.WriteLine();
            Console.WriteLine(new string('-', 50));           

        }
    }
}
