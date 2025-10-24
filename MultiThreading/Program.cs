namespace MultiThreading
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Thread.CurrentThread.Name = "Main Thread";
            //Console.WriteLine(Thread.CurrentThread.Name);
            //Console.WriteLine($"BackGround Thread: { Thread.CurrentThread.IsBackground}");


            var wallet = new Wallet("Mostafa", 80);

            #region Thread 1
            Thread t1 = new Thread(wallet.RunRandomTransactions);


            t1.Name = "T1";
            //Console.WriteLine(t1.Name);
            //Console.WriteLine($"BackGround Thread: {t1.IsBackground}");
            Console.WriteLine(value: $"after declaration {t1.Name} state is : {t1.ThreadState}");
            t1.Start();
            Console.WriteLine(value: $"after start {t1.Name} state is : {t1.ThreadState}");

            #region Join
            t1.Join();   // معناها ان الثريد دا لازم يخلص شغله الاول وبعد كدا الثريد الي هو اتعمل من خلاله الجحوين يكمل 
            #endregion
            #endregion

            #region Thread 2        
            Thread t2 = new Thread( new ThreadStart(wallet.RunRandomTransactions));
            t2.Name = "T2";
            //Console.WriteLine(21.Name); 
            //Console.WriteLine($"BackGround Thread: {t2.IsBackground}");
            Console.WriteLine(value: $"after declaration {t2.Name} state is : {t2.ThreadState}");
            t2.Start();
            Console.WriteLine(value: $"after start {t2.Name} state is : {t2.ThreadState}");

            #region Join
            t2.Join();  // معناها ان الثريد دا لازم يخلص شغله الاول وبعد كدا الثريد الي هو اتعمل من خلاله الجحوين يكمل 
            #endregion
            #endregion

            Console.WriteLine(wallet);

            Console.ReadKey();







        }
    }
    public class Wallet
    {


        public string Name { get; set; }
        public int BitCoins { get; set; }

        public Wallet(string name, int bitCoins)
        {
            Name = name;
            BitCoins = bitCoins;
        }

        public void Debit(int amount)
        {

            Thread.Sleep(1000);
            BitCoins -= amount;

            Console.WriteLine($"Thread: {Thread.CurrentThread.ManagedThreadId} - {Thread.CurrentThread.Name} " +
                  $"Processor Id {Thread.GetCurrentProcessorId()} - {amount}");
        }
        public void Credit(int amount)
        {
            Thread.Sleep(1000);
            BitCoins += amount;

            Console.WriteLine($"Thread: {Thread.CurrentThread.ManagedThreadId} - {Thread.CurrentThread.Name} " +
                  $"Processor Id {Thread.GetCurrentProcessorId()} + {amount}");
        }

        public void RunRandomTransactions()
        {


            int[] amounts = { 10, 20, 30, -20, 10, -10, 30, -10, 40, -20 };

            foreach (int amount in amounts)
            {
                var absValue = Math.Abs(amount);

                if (amount < 0)
                    Debit(absValue);
                else
                    Credit(absValue);

      
            }



        }
        public override string ToString()
        {
            return $"{Name} => {BitCoins} BitCoins";
        }
    }
    }
