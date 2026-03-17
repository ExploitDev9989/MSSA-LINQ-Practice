namespace _10._2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> nums = new List<int> { 2, -1, 3, -3, 10, -200 };
            var result = nums.Where(n => n > 0).ToList();
            foreach (var item in result)
            {
                Console.Write(" " + item);
            }
            Console.WriteLine("\n\n");
            List<Employee> employees = new List<Employee>
            {
                new Employee { Name = "Miguel", Salary = 50001, Age = 25 },
                new Employee { Name = "Kimberly", Salary = 60000, Age = 24 },
                new Employee { Name = "Meatball", Salary = 5000, Age = 6 },
                new Employee { Name = "David", Salary = 30000, Age = 31 },
                new Employee { Name = "Sarah", Salary = 65000, Age = 29 },
                new Employee { Name = "John", Salary = 48000, Age = 20 }


            };
            var employee2 = employees.Where(e => e.Salary > 50000 && e.Age < 30).ToList();
            foreach (var item in employee2)
            {
                Console.WriteLine($"{item.Name} - Salary: {item.Salary}, Age: {item.Age}");
            }
            Console.WriteLine("\n\n");

            List<string> names = new List<string> { "ROME", "LONDON", "NAIROBI", "CALIFORNIA", "ZURICH", "NEW DELHI", "AMSTERDAM", "ABU DHABI", "PARIS" };
            var resultss = names.Where(n => n.StartsWith("A") && n.EndsWith("M")).ToList();
            foreach (var item in resultss)
            {
                Console.WriteLine(item);

            }
            Console.WriteLine("\n\n");

            List<int> numbers = new List<int> { 55, 200, 740, 76, 230, 482, 95 };
            var resultss2 = numbers.Where(n => n > 80).ToList();
            foreach (var item in resultss2)
            {
                Console.WriteLine(item);
            }
        }
    }
}
