namespace LogisticsSimulation.Models
{
    public class City
    {
        public string Name { get; set; }
        public Dictionary<City, int> Neighbors { get; set; }

        public City(string name)
        {
            Name = name;
            Neighbors = new Dictionary<City, int>();
        }

        public void AddNeighbor(City city, int distance)
        {
            if (distance < 0) throw new ArgumentException("Η απόσταση δεν μπορεί να είναι αρνητική.");
            Neighbors[city] = distance;
        }
    }
}
