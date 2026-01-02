namespace LogisticsSimulation.Models
{
    public class Truck
    {
        public string Id { get; set; }
        public int Capacity { get; set; } // σε μονάδες
        public bool IsAvailable { get; set; } = true;

        public Truck(string id, int capacity)
        {
            if (capacity <= 0)
                throw new ArgumentException("Η χωρητικότητα πρέπει να είναι θετική.");

            Id = id;
            Capacity = capacity;
        }

        public double CalculateCost(int distance)
        {
            if (distance < 0)
                throw new ArgumentException("Η απόσταση δεν μπορεί να είναι αρνητική.");

            // 10€ ανά 100 km
            return (distance / 100.0) * 10;
        }
    }
}
