using System;

namespace OOBasicsDemo_v4
{
    public class DatabaseTimeSheet : ITimeSheet
    {
        public void AddEntry(string employeeName, int hours)
        {
            Console.WriteLine($"[Database] Saved overtime entry: {employeeName}, {hours} hour(s).");
        }
    }
}
