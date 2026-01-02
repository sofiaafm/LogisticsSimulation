namespace LogisticsSimulation.Models
{
    public class Warehouse
    {
        public string Location { get; set; }
        public int ShortTermCapacity { get; set; }
        public int LongTermCapacity { get; set; }

        public Warehouse(string location, int shortTerm, int longTerm)
        {
            Location = location;
            ShortTermCapacity = shortTerm;
            LongTermCapacity = longTerm;
        }
    }
}
