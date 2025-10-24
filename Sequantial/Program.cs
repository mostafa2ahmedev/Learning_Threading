namespace Sequantial
{
    internal class Program
    {
        static void Main(string[] args)
        {

            var wallet = new Wallet("Mostafa", 80);

            wallet.RunRandomTransactions();
            Console.WriteLine("-------------");
            Console.WriteLine($"{wallet}\n");
        


            wallet.RunRandomTransactions();
            Console.WriteLine("-------------");
            Console.WriteLine($"{wallet}\n");


            Console.ReadKey();
        }


    }

    public class Wallet {
 

        public string Name { get; set; }
        public int BitCoins { get; set; }

        public Wallet(string name, int bitCoins)
        {
            Name = name;
            BitCoins = bitCoins;
        }

        public void Debit(int amount) { 
        
         BitCoins -= amount;

        }
        public void Credit(int amount)
        {
            BitCoins += amount;
        }

        public void RunRandomTransactions() {


            int[] amounts = { 10,20,30,-20,10,-10,30,-10,40,-20};

            foreach (int amount in amounts) { 
            var absValue = Math.Abs(amount);

                if(amount < 0)
                    Debit(absValue);
                else
                    Credit(absValue);

                Console.WriteLine($"Thread: {Thread.CurrentThread.ManagedThreadId}," +
                    $"Processor Id {Thread.GetCurrentProcessorId()} , {amount}");
            }
        


        }
        public override string ToString()
        {
            return $"{Name} => {BitCoins} BitCoins";
        }
    }
}
