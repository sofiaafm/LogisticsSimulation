namespace LogisticsSimulation.Models
{
    public enum CustomerType
    {
        Producer,   // στέλνει προϊόντα στις αποθήκες
        Consumer    // παραλαμβάνει προϊόντα από τις αποθήκες
    }

    public enum StorageType
    {
        ShortTerm,
        LongTerm
    }

    public class Customer
    {
        public string Name { get; set; }
        public City City { get; set; }
        public CustomerType Type { get; set; }
        public StorageType Storage { get; set; }

        public int WeeklyEvents { get; set; } = 2; // 2 παραδόσεις/παραλαβές ανά εβδομάδα

        public Customer(string name, City city, CustomerType type, StorageType storage)
        {
            Name = name;
            City = city;
            Type = type;
            Storage = storage;
        }
    }
}
