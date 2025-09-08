using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam
{
    internal class Dispatcher
    {
        private PassengerStop passengerStop;
        private Random random;
        private Barrier barrier;
        private AutoResetEvent autoResetEvent;

        public Dispatcher(PassengerStop passengerStop, Barrier barrier, AutoResetEvent autoResetEvent)
        {
            this.passengerStop = passengerStop;
            this.barrier = barrier;
            this.autoResetEvent = autoResetEvent;
            random = new Random();
        }

        public void SimulateWork()
        {
            new Thread(() =>
            {
                while (true)
                {
                    Thread.Sleep(random.Next(3000, 5000));
                    int newPassengers = random.Next(1, passengerStop.maxBoarding);

                    passengerStop.AddPassengers(newPassengers);

                    autoResetEvent.Set();
                    barrier.SignalAndWait();
                }
            }).Start();
        }
    }
}
