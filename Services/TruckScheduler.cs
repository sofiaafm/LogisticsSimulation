using LogisticsSimulation.Models;

namespace LogisticsSimulation.Services
{
    public class TruckScheduler
    {
        private List<Truck> _trucks;

        public TruckScheduler(List<Truck> trucks)
        {
            _trucks = trucks;
        }

        // ------- BASIC POLICY: First Available Truck ---------
        public Truck AssignTruck(int requiredVolume)
        {
            foreach (var truck in _trucks)
            {
                if (truck.IsAvailable && truck.Capacity >= requiredVolume)
                {
                    truck.IsAvailable = false;  // Κλειδώνουμε το φορτηγό για αυτό το δρομολόγιο
                    return truck;
                }
            }

            return null; // αν δεν βρέθηκε κατάλληλο φορτηγό
        }

        // μετά από κάθε δρομολόγιο το φορτηγό γίνεται ξανά διαθέσιμο
        public void ReleaseTruck(Truck truck)
        {
            truck.IsAvailable = true;
        }

        // ------- OPTIONAL POLICY: Shortest Distance First -------
        public Truck AssignOptimalTruck(int requiredVolume, int distance)
        {
            // Τα μικρότερα φορτηγά είναι φτηνότερα για μικρές διαδρομές
            return _trucks
                .Where(t => t.IsAvailable && t.Capacity >= requiredVolume)
                .OrderBy(t => t.Capacity) // μικρότερο φορτηγό πρώτα
                .FirstOrDefault();
        }
    }
}
