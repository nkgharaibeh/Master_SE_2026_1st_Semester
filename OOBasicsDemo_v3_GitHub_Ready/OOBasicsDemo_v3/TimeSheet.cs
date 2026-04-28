using System;

namespace OOBasicsDemo_v3
{
    /// <summary>
    /// Concrete implementation of the ITimeSheet interface.
    ///
    /// This class explains HOW overtime is recorded.
    /// In this simple demo, the implementation writes to the console.
    ///
    /// In a future version, we could replace this class with:
    /// - FileTimeSheet
    /// - DatabaseTimeSheet
    /// - CloudTimeSheet
    ///
    /// Employee would not need to change as long as the new class
    /// implements ITimeSheet.
    /// </summary>
    public class TimeSheet : ITimeSheet
    {
        public void AddEntry(string employeeName, int hours)
        {
            Console.WriteLine($"Recorded that {employeeName} worked {hours} overtime hour(s).");
        }
    }
}
