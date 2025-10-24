namespace RaceCondition
{
    internal class Program
    {
        static void Main(string[] args)
        {
   
            Wallet wallet = new Wallet("mostafa",50);
            //wallet.Debit(40);
            //wallet.Debit(30);

            var t1 = new Thread(()=>wallet.Debit(40));

            var t2 = new Thread(() => wallet.Debit(30));
            t1.Start();
            t2.Start();

            t1.Join();
            t2.Join();

            Console.WriteLine(wallet);
            Console.ReadLine();

        }
    }
}
    public class Wallet
    {

    private readonly object bitCoinsLock = new object();
        public string Name { get; set; }
        public int BitCoins { get; set; }

        public Wallet(string name, int bitCoins)
        {
            Name = name;
            BitCoins = bitCoins;
        }

        public void Debit(int amount)
        {

        lock (bitCoinsLock) {

            if (BitCoins >= amount)
            {
                //Console.WriteLine($"ThreadId:{Thread.CurrentThread.ManagedThreadId}");
                Thread.Sleep(1000);
                BitCoins -= amount;
            }

        }




    }
        public void Credit(int amount)
        {
       
                Thread.Sleep(1000);
                BitCoins += amount;

        }

       

        
        public override string ToString()
        {
            return $"{Name} => {BitCoins} BitCoins";
        }
    }
