using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlarmSystem
{
    public delegate void AlarmHandler();

    public class Alarm
    {
        public event AlarmHandler OnAlarmTriggered;

        public void TriggerAlarm()
        {
            Console.WriteLine("Alarm is triggered!");
            OnAlarmTriggered?.Invoke();
        }
    }

    class Program
    {
        static void RespondToAlarm()
        {
            Console.WriteLine("Warning! Take action immediately!");
        }

        static void Main()
        {
            Alarm myAlarm = new Alarm();
            myAlarm.OnAlarmTriggered += RespondToAlarm;
            myAlarm.TriggerAlarm();
        }
    }
}