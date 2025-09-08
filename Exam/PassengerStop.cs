using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam
{
    internal class PassengerStop
    {
        private object lockObj;
        private int waitingPassengers;
        public int maxBoarding;
        private Semaphore semaphore;

        public int GetPassengers()
        {
            return waitingPassengers;
        }

        public PassengerStop(int maxBoarding)
        {
            lockObj = new object();
            waitingPassengers = 0;
            this.maxBoarding = maxBoarding;
            semaphore = new Semaphore(0, this.maxBoarding);
        }
        public void AddPassengers(int value)
        {
            lock (lockObj)
            {
                waitingPassengers += value;
                Console.WriteLine($"Добавлено: {value} пассажиров. Ожидающих - {waitingPassengers}");
                semaphore.Release(value);
            }
        }
        public int BoardPassengers(int maxCount)
        {
            int boarded = 0;

            for (int i = 0; i < maxCount; i++)
            {
                if (semaphore.WaitOne(1000))
                {
                    lock (lockObj)
                    {
                        if (waitingPassengers > 0)
                        {
                            waitingPassengers--;
                            boarded++;
                        }
                    }
                }
            }

            Console.WriteLine($"Посажено пассажиров - {boarded}. Ожидающих - {waitingPassengers}");
            return boarded;
        }
    }
}
