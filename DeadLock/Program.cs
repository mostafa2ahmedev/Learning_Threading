using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;

namespace DeadLock
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Wallet wallet01 = new Wallet(1,"mostafa", 100);

            Wallet wallet02 = new Wallet(2,"Ahmed", 50);

            Console.WriteLine( "Before Transaction");
            Console.WriteLine("----------");
            Console.Write(wallet01+ " , "); Console.Write(wallet02 + " , "); Console.WriteLine();
            Console.WriteLine("After Transaction");
            Console.WriteLine("----------");

            var transferManager01 = new TransferManager(wallet01,wallet02,50); ;//from   to
            var transferManager02 = new TransferManager(wallet02, wallet01, 30);//to   from


            var t1 = new Thread(transferManager01.Transfer02);
            t1.Name = "T1";
            var t2 = new Thread(transferManager02.Transfer02);
            t2.Name = "T2";

            t1.Start(); 
            t2.Start();

            t1.Join();
            t2.Join();
            //transferManager01.Transfer();
            Console.Write(wallet01 + " , "); Console.Write(wallet02 + " , "); Console.WriteLine();
            Console.ReadKey();



        }
    }
    public class Wallet
    {

        private readonly object bitCoinsLock = new object();

        public int Id { get; set; }
        public string Name { get; set; }
        public int BitCoins { get; set; }

        public Wallet(int id , string name, int bitCoins)
        {
            Id = id;
            Name = name;
            BitCoins = bitCoins;
        }

        public void Debit(int amount)
        {

            lock (bitCoinsLock)
            {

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

    public class TransferManager {
        private Wallet from;
        private Wallet to;
        private int amountToTransfer;

        public TransferManager(Wallet from,Wallet to,int amountToTransfer)
        {
            this.from = from;
            this.to = to;
            this.amountToTransfer = amountToTransfer;
        }

        public void Transfer() {
            //Console.WriteLine($"{Thread.CurrentThread.Name} trying to lock .... {from}");
            //lock (from) {
            //    //lock from and to  from both treads
            //    Console.WriteLine($"{Thread.CurrentThread.Name} lock acquired .... {from}");
            //    Thread.Sleep(1000);
            //    Console.WriteLine($"{Thread.CurrentThread.Name} trying to lock  .... {to}");

            //    lock (to) {
            //        Console.WriteLine($"{Thread.CurrentThread.Name} lock acquired .... {to}");
            //        from.Debit(amountToTransfer);
            //        to.Credit(amountToTransfer);
            //    }
            //}

            Console.WriteLine($"{Thread.CurrentThread.Name} trying to lock .... {from}");

            lock (from) //Mostafa   // Ahmed
            {

                Console.WriteLine($"{Thread.CurrentThread.Name} lock acquired .... {from}");
                Thread.Sleep(1000);
                Console.WriteLine($"{Thread.CurrentThread.Name} trying to lock  .... {to}");
                if (Monitor.TryEnter(to, 1000))  
                {
                    Console.WriteLine($"{Thread.CurrentThread.Name} lock acquired .... {to}");
                    try
                    {
                        from.Debit(amountToTransfer);
                        to.Credit(amountToTransfer);
                    }
                    catch
                    {


                    }
                    finally
                    {
                        Monitor.Exit(to);
                    }

                }
                else {
                    Console.WriteLine($"{Thread.CurrentThread.Name} unable to acquire lock on {to}");

                }

            }



        
            }


        public void Transfer02()
        {


            var lock01 = from.Id < to.Id ? from : to;
            var lock02 = from.Id < to.Id ? to : from;

            Console.WriteLine($"{Thread.CurrentThread.Name} trying to lock .... {from}");

            lock (lock01)
            {
                //lock from and to  from both treads
                Console.WriteLine($"{Thread.CurrentThread.Name} lock acquired .... {from}");//T1 
                Thread.Sleep(1000);
                Console.WriteLine($"{Thread.CurrentThread.Name} trying to lock  .... {to}");

                lock (lock02)
                {
                    Console.WriteLine($"{Thread.CurrentThread.Name} lock acquired .... {to}");
                    from.Debit(amountToTransfer);
                    to.Credit(amountToTransfer);
                }
            }

        }
    }
    }

