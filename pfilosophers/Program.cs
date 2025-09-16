using philosophers;
using System.ComponentModel.DataAnnotations.Schema;
using System.Reflection.Metadata.Ecma335;

namespace philosophers
{
    /// <summary>
    /// Simple math class created to "circulize" numbers 
    /// </summary>
    class Ring
    {
        int number;
        int mod;

        public int Number { get => number; }

        public Ring(int number, int mod)
        {
            this.mod = mod;
            this.number = number;
        }

        public static Ring operator++(Ring ring)
        {
            Ring _new = new(0, 0);
            _new.number = (ring.number + 1) % ring.mod;
            _new.mod = ring.mod;
            return _new;
        }
        public static Ring operator+(Ring a, Ring b)
        {
            if (a.mod != b.mod || 
                a.mod == 0 ||
                b.mod == 0)
            {
                return new Ring(0, 0);
            }
            int newNumber = (a.number + b.number) % a.mod;
            return new Ring(newNumber, a.mod);
        }
    }

    public class Philosophers
    {
        static int phylosopherCount = 5;
        static bool[] forks = new bool[5];
        Philosopher[] philosophers = new Philosopher[5];
        static bool GetFork(int i)
        {
            return forks[i];
        }
        static void SetFork(int i, bool fork)
        {
            forks[i] = fork;
        }
        /// <summary>
        /// Create dining philosophers simulation. Has members:<br></br>
        /// <strong>forks</strong> is an array showing for each fork if it already taken<br></br>
        /// <strong>philosophers</strong> is an array of single "philosophers"<br></br>
        /// <strong>threads</strong> created for each phylosophes to simulate his behavior
        /// </summary>
        /// <param name="max">Count of philosophers, 5 as default</param>
        public Philosophers(int max = 5)
        {
            phylosopherCount = max;
            philosophers = new Philosopher[max];
            forks = new bool[max];
            for (int i = 0; i < max; i++)
            {
                philosophers[i] = new(new Ring(i, max));
                forks[i] = false;
            }
            threads = new Thread[max];

        }
        /// <summary>
        /// Class represent a single philosopher
        /// </summary>
        partial class Philosopher
        {
            /// <summary>
            /// Philosopher constructoe
            /// </summary>
            /// <param name="index">"Index" of philosopher"</param>
            public Philosopher(Ring index)
            {
                Random random = new Random();
                phylosopherIndex = index;
                state = (random.Next(2) == 0);
            }
            Ring phylosopherIndex;
            bool state;
            bool IsThinking{ get => state; }
            bool IsEating { get => !state; }
            /// <summary>
            /// Simulate philosopher's behavior
            /// </summary>
            public void Loop()
            {
                while (true)
                {
                    Do();
                }
            }
            /// <summary>
            /// Do single action of philosopher (eating or thinking)
            /// </summary>
            void Do()
            {
                Random random = new();
                state = !state;
                int time = random.Next(0, 10);
                if (IsThinking)
                {
                    Thinking(time);
                }
                if (IsEating)
                {
                    Eating(time);
                }
                    
            }
            /// <summary>
            /// Simulate "thinking" action
            /// </summary>
            /// <param name="time"></param>
            void Thinking(int time)
            {
                Console.WriteLine($"Philosopher {phylosopherIndex.Number} is thinking, {forks[0]}, {forks[1]}, {forks[2]}, {forks[3]}, {forks[4]}");
                Thread.Sleep(time);
            }
            /// <summary>
            /// Simulate "eating" action
            /// </summary>
            /// <param name="time"></param>
            void Eating(int time)
            {
                switch (phylosopherIndex.Number)
                {
                    case 1:
                        Console.WriteLine($"Philosopher {phylosopherIndex.Number}: Available forks: {forks[phylosopherIndex.Number]}, {forks[(phylosopherIndex++.Number)]}");
                        TakeRightFork();
                        TakeLeftFork();
                        Console.WriteLine($"Philosopher {phylosopherIndex.Number} is eating, {forks[0]}, {forks[1]}, {forks[2]}, {forks[3]}, {forks[4]}");
                        Thread.Sleep(time);
                        break;
                    default:
                        Console.WriteLine($"Philosopher {phylosopherIndex.Number}: Available forks: {forks[phylosopherIndex.Number]}, {forks[(phylosopherIndex++.Number)]}");
                        TakeLeftFork();
                        TakeRightFork();
                        Console.WriteLine($"Philosopher {phylosopherIndex.Number} is eating, {forks[0]}, {forks[1]}, {forks[2]}, {forks[3]}, {forks[4]}");
                        Thread.Sleep(time);
                        break;

                }
                ReturnLeftFork();
                ReturnRightFork();
            }
            /// <summary>
            /// Represents taking fork action
            /// </summary>
            /// <param name="index"></param>
            private void TakeFork(int index)
            {
                while (Philosophers.GetFork(index))
                {
                    Thread.Sleep(10);
                }
                SetFork(index, true);
            }
            /// <summary>
            /// Represents taking "left" fork action
            /// </summary>
            void TakeLeftFork()
            {
                TakeFork(phylosopherIndex.Number);
            }
            /// <summary>
            /// Represents taking "right" fork action
            /// </summary>
            void TakeRightFork()
            {
                Ring forkIndex = new(1, phylosopherCount);
                TakeFork((phylosopherIndex + forkIndex).Number);
            }
            /// <summary>
            /// Represents returning fork action
            /// </summary>
            /// <param name="index"></param>
            private void ReturnFork(int index)
            {
                SetFork(index, false);
            }
            /// <summary>
            /// Represents returning "left" fork action
            /// </summary>
            void ReturnLeftFork()
            {
                ReturnFork(phylosopherIndex.Number);
            }
            /// <summary>
            /// Represents returning "right" fork action
            /// </summary>
            void ReturnRightFork()
            {
                Ring forkIndex = new(1, phylosopherCount);
                ReturnFork((phylosopherIndex + forkIndex).Number);
            }
        }
        Thread[] threads;
        /// <summary>
        /// Starts simulation for all threads
        /// </summary>
        public void StartPhylosophers()
        {
            for (int i = 0; i < phylosopherCount; i++)
            {
                threads[i] = new Thread(StartPhylosopher);
                threads[i].Start(philosophers[i]);
            }
        }
        /// <summary>
        /// Starts simulation for one philosopher
        /// </summary>
        /// <param name="obj"></param>
        private static void StartPhylosopher(object obj)
        {
            var p = (Philosopher)obj;
            p.Loop();
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
        Philosophers philosopher = new(5);
            philosopher.StartPhylosophers();
        }
    }
}
