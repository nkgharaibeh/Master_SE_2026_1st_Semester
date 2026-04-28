namespace OOBasicsDemo_v3
{
    /// <summary>
    /// Interface = Contract.
    ///
    /// This interface defines WHAT a TimeSheet-like component should do,
    /// but it does not define HOW the work is done.
    ///
    /// In CBD terms:
    /// - ITimeSheet is the provided contract.
    /// - Employee can depend on this contract instead of depending
    ///   on a specific concrete class.
    /// </summary>
    public interface ITimeSheet
    {
        /// <summary>
        /// Adds an overtime entry for an employee.
        /// </summary>
        /// <param name="employeeName">The name of the employee.</param>
        /// <param name="hours">The number of overtime hours.</param>
        void AddEntry(string employeeName, int hours);
    }
}
