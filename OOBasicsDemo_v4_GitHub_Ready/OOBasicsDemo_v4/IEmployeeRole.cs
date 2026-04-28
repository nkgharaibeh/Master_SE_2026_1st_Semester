namespace OOBasicsDemo_v4
{
    /// <summary>
    /// Role interface for composition.
    /// Employee has-a IEmployeeRole.
    /// </summary>
    public interface IEmployeeRole
    {
        string RoleName { get; }
        string BuildEmail(string username);
        void PerformRoleAction(string employeeName);
    }
}
