namespace ThreadPools
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //1.
            ThreadPool.QueueUserWorkItem(new WaitCallback(Print));
            Console.ReadKey();
            //2.
            Task.Run(Print);
           Console.ReadKey();



            var employee = new Employee();
            ThreadPool.QueueUserWorkItem(new WaitCallback(CalculateSalary),employee);
            Console.ReadKey();


        }

        private static void Print(object state) {

            Console.WriteLine($"Thread Id :{Thread.CurrentThread.ManagedThreadId}, Thread Name:{Thread.CurrentThread.Name}");
            Console.WriteLine($"Is Pooled thread: {Thread.CurrentThread.IsThreadPoolThread}");
            Console.WriteLine($"Background: {Thread.CurrentThread.IsBackground}");

            for (int i = 0; i < 10; i++) {

                Console.WriteLine($"Cycle{i+1}");
            }
        }
        private static void Print()
        {

            Console.WriteLine($"Thread Id :{Thread.CurrentThread.ManagedThreadId}, Thread Name:{Thread.CurrentThread.Name}");
            Console.WriteLine($"Is Pooled thread: {Thread.CurrentThread.IsThreadPoolThread}");
            Console.WriteLine($"Background: {Thread.CurrentThread.IsBackground}");

            for (int i = 0; i < 10; i++)
            {

                Console.WriteLine($"Cycle{i + 1}");
            }
        }
        private static void CalculateSalary(object state) { 
        
            var emp = state as Employee;
            if (emp is null) 
                return;
            emp.TotalSalary = emp.TotalSalary * emp.Rate;
            Console.WriteLine(emp.TotalSalary.ToString("C"));
            
        }
    }

    public class Employee { 
    
        public decimal TotalHours { get; set; }
        public decimal Rate { get; set; }
        public decimal TotalSalary { get; set; }
    }
}
