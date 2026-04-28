namespace OOBasicsDemo_v4
{
    /// <summary>
    /// Interface as a contract: defines WHAT a timesheet component should do.
    /// </summary>
    public interface ITimeSheet
    {
        void AddEntry(string employeeName, int hours);
    }
}
