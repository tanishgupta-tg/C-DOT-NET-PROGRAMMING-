using System;

namespace LabPractical.OtherUnit;

public class Alarm
{
    public delegate void AlarmTriggeredEventHandler(object sender, string message);
    public event AlarmTriggeredEventHandler? AlarmTriggered;

    public void Trigger(string message)
    {
        AlarmTriggered?.Invoke(this, message);
    }
}

public static class Q41_DelegatesAndEvents
{
    public static void Main()
    {
        var alarm = new Alarm();
        alarm.AlarmTriggered += OnAlarmTriggered;
        alarm.Trigger("Low balance warning!");
    }

    private static void OnAlarmTriggered(object sender, string message)
    {
        Console.WriteLine($"Alarm received: {message}");
    }
}

