using System;
using System.Collections.Generic;

namespace ConsoleApp
{
    class Program
    {
        static void Main(string[] args)
        {
            // Örnek veri oluşturma
            var people = new List<Person>
            {
                new Person { Name = "Alice", Age = 30, BirthDate = new DateTime(1993, 5, 1) },
                new Person { Name = "Bob", Age = 25, BirthDate = new DateTime(1998, 8, 14) },
                new Person { Name = "Charlie", Age = 35, BirthDate = new DateTime(1988, 3, 22) }
            };

            // Verileri console'a yazdırmak için yazdırma fonksiyonunu çağırıyoruz
            TableOfRecordsCreator.WriteTable(people, Console.Out);

            // Debug yapmak için burada kodunuzu kontrol edebilirsiniz
            Console.ReadLine();
        }
    }
}
