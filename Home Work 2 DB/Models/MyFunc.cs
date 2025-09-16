using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Home_Work_2_DB.Models
{
    internal class MyFunc
    {
        public void MyFuncLinq()
        {
            List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            int sum = 0;
            var evenNumbers = numbers.Where(n => n % 2 == 0);
            foreach (var number in evenNumbers)
            {
                Console.WriteLine(number);
                if (number > 5)
                {
                    sum += number;
                }
            }
            Console.WriteLine($"Sum of even numbers greater than 5: {sum}");

            var students = new List<Student>
            { new Student("Андрiй", 18),
              new Student("Марiя", 20),
              new Student("Олена", 17),
              new Student("Iгор", 22)
            };

            var namesStudents = students.Select(s => s.Name);
            foreach (var name in namesStudents.Distinct())
            {
                Console.WriteLine(name);
            }

            var nameAge = students.Select(s => new List<string> { $"Name: {s.Name}, Age: {s.Age}" });
            foreach (var entry in nameAge.SelectMany(list => list))
            {
                Console.WriteLine(entry);
            }

            var products = new List<Product>
            {
                new Product("Ноутбук", 20000m),
                new Product("Мишка", 500m),
                new Product("Клавiатура", 1500m),
                new Product("Монiтор", 8000m)
            };
            var expensiveProducts = products.Where(p => p.Price > 1000m);
            foreach (var product in expensiveProducts)
            {
                Console.WriteLine($"{product.Name} - {product.Price}");
            }
            var nameProducts = products.Where(p => p.Name.ToUpper().StartsWith("М")).Select(p => p.Name);
            foreach (var name in nameProducts)
            {
                Console.WriteLine(name);
            }

            List<string> names = new List<string> { "Олег", "Iрiна", "Марiя", "Андрiй", "Богдан" };
            var sortedNames = names.OrderBy(name => name);
            foreach (var name in sortedNames)
            {
                Console.WriteLine(name);
            }
            var sortedNamesDesc = names.OrderByDescending(name => name);
            foreach (var name in sortedNamesDesc)
            {
                Console.WriteLine(name);
            }

            var students_1 = new List<Students_1>
            {
                new Students_1("Iгор", "IT"),
                new Students_1("Марiя", "Економiка"),
                new Students_1("Олена", "IT"),
                new Students_1("Катерина", "Фiлологiя"),
                new Students_1("Богдан", "Економiка")
            };
            var groupedStudents = students_1.GroupBy(s => s.Faculty);
            foreach (var group in groupedStudents)
            {
                Console.WriteLine($"Faculty: {group.Key}");
                foreach (var student in group)
                {
                    Console.WriteLine($" - {student.Name}");
                }
            }

            var groupedStudentsCount = students_1
                .GroupBy(s => s.Faculty)
                .Select(g => new { Faculty = g.Key, Count = g.Count() });
            foreach (var group in groupedStudentsCount)
            {
                Console.WriteLine($"Faculty: {group.Faculty}, Count: {group.Count}");
            }

            List<int> list1 = new List<int> { 1, 2, 3, 4, 5 };
            List<int> list2 = new List<int> { 4, 5, 6, 7, 8 };

            var intersection = list1.Intersect(list2);

            Console.WriteLine("Intersection:");
            foreach (var number in intersection)
            {
                Console.WriteLine(number);
            }

            var union = list1.Union(list2);
            Console.WriteLine("Union:");
            foreach (var number in union)
            {
                Console.WriteLine(number);
            }

            var difference = list1.Except(list2);
            Console.WriteLine("Difference (list1 - list2):");
            foreach (var number in difference)
            {
                Console.WriteLine(number);
            }
        }
    }
}
