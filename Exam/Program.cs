namespace Exam
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var passengerStop = new PassengerStop(6);
            var autoResetEvent = new AutoResetEvent(false);
            var barrier = new Barrier(2);

            var bus = new Bus(150, 4, passengerStop, barrier, autoResetEvent);
            var dispatcher = new Dispatcher(passengerStop, barrier, autoResetEvent);

            bus.SimulateWork();
            dispatcher.SimulateWork();

            Console.ReadLine();
        }
    }
}
