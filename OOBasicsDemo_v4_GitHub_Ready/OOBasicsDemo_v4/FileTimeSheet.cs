using System;

namespace OOBasicsDemo_v4
{
    public class FileTimeSheet : ITimeSheet
    {
        public void AddEntry(string employeeName, int hours)
        {
            Console.WriteLine($"[File] Written overtime entry: {employeeName}, {hours} hour(s).");
        }
    }
}
