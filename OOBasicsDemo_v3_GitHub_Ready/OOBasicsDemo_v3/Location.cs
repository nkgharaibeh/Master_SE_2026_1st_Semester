namespace OOBasicsDemo_v3
{
    /// <summary>
    /// Location represents a work location.
    ///
    /// OOP relationship:
    /// Employee has-a Location.
    ///
    /// CBD interpretation:
    /// Location is a small supporting component/value object
    /// used by Employee to describe part of its state.
    /// </summary>
    public class Location
    {
        private readonly string name;

        public Location(string name)
        {
            this.name = name;
        }

        public string GetName()
        {
            return name;
        }
    }
}
