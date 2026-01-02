using LogisticsSimulation.Models;

namespace LogisticsSimulation.Services
{
    public class DistanceCalculator
    {
        private Dictionary<(string, string), int> _distances;

        public DistanceCalculator()
        {
            _distances = new Dictionary<(string, string), int>();

            LoadDistances();
        }

        private void LoadDistances()
        {
            // --------------------------
            // Πραγματικές ενδεικτικές αποστάσεις (μπορείς να τις αλλάξεις)
            // --------------------------

            AddDistance("Αθήνα", "Λαμία", 215);
            AddDistance("Λαμία", "Λάρισα", 140);
            AddDistance("Λάρισα", "Θεσσαλονίκη", 150);
            AddDistance("Θεσσαλονίκη", "Καβάλα", 150);
            AddDistance("Καβάλα", "Ξάνθη", 50);
            AddDistance("Ξάνθη", "Κομοτηνή", 35);
            AddDistance("Κομοτηνή", "Αλεξανδρούπολη", 55);

            AddDistance("Θεσσαλονίκη", "Σέρρες", 85);
            AddDistance("Θεσσαλονίκη", "Κιλκίς", 50);
            AddDistance("Θεσσαλονίκη", "Βέροια", 70);
            AddDistance("Βέροια", "Κοζάνη", 75);

            AddDistance("Λάρισα", "Τρίκαλα", 25);
            AddDistance("Λάρισα", "Βόλος", 60);

            // πρόσθεσε όσες πόλεις θες
        }

        private void AddDistance(string cityA, string cityB, int distance)
        {
            _distances[(cityA, cityB)] = distance;
            _distances[(cityB, cityA)] = distance;
        }

        public int GetDistance(string cityA, string cityB)
        {
            if (_distances.TryGetValue((cityA, cityB), out int dist))
                return dist;

            throw new Exception($"Δεν υπάρχει δηλωμένη απόσταση μεταξύ {cityA} και {cityB}");
        }
    }
}
