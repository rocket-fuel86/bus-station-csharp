using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam
{
    internal class Bus
    {
        private int id;
        private int capacity;
        private PassengerStop passengerStop;
        private Barrier barrier;
        private AutoResetEvent autoResetEvent;

        public Bus(int id, int capacity, PassengerStop passengerStop, Barrier barrier, AutoResetEvent autoResetEvent)
        {
            this.id = id;
            this.capacity = capacity;
            this.passengerStop = passengerStop;
            this.barrier = barrier;
            this.autoResetEvent = autoResetEvent;
        }
        public void SimulateWork()
        {
            new Thread(() =>
            {
                while (true)
                {
                    autoResetEvent.WaitOne();

                    Console.WriteLine($"Автобус №{id} подъехал.");

                    int boarded = passengerStop.BoardPassengers(capacity);

                    barrier.SignalAndWait();

                    Console.WriteLine($"Автобус №{id} забрал {boarded} пассажиров. Ожидающих {passengerStop.GetPassengers()}");

                    Thread.Sleep(4000);
                }
            }).Start();
        }
    }
}
