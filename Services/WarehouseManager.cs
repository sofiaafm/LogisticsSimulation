using System;
using System.Collections.Generic;
using LogisticsSimulation.Models;

namespace LogisticsSimulation.Services
{
    public class WarehouseManager
    {
        public List<City> Cities { get; private set; }
        public List<Customer> Customers { get; private set; }
        public List<Truck> Trucks { get; private set; }

        public WarehouseManager()
        {
            Cities = new List<City>();
            Customers = new List<Customer>();
            Trucks = new List<Truck>();
        }

        public void AddCity(City city)
        {
            if (city == null) throw new ArgumentNullException(nameof(city));
            Cities.Add(city);
        }

        public void AddCustomer(Customer customer)
        {
            if (customer == null) throw new ArgumentNullException(nameof(customer));
            Customers.Add(customer);
        }

        public void AddTruck(Truck truck)
        {
            if (truck == null) throw new ArgumentNullException(nameof(truck));
            Trucks.Add(truck);
        }

        // Βρίσκει το πρώτο διαθέσιμο φορτηγό (απλό logic)
        public Truck GetAvailableTruck()
        {
            foreach (var t in Trucks)
            {
                if (t.IsAvailable)
                    return t;
            }
            return null;
        }

        // Απλό Assign χωρίς distances / profits
        public bool AssignDelivery(Customer customer)
        {
            if (customer == null) return false;

            var truck = GetAvailableTruck();
            if (truck == null) return false;

            // MARK AS BUSY
            truck.IsAvailable = false;

            // --- ΕΔΩ ΘΑ ΠΡΟΣΘΕΣΟΥΜΕ DISTANCE LATER ΟΤΑΝ ΜΟΥ ΔΩΣΕΙΣ ΤΟ DistanceCalculator.cs ---

            Console.WriteLine($"Truck {truck.Id} assigned to customer {customer.Name}");

            // Για απλότητα: αμέσως ολοκληρώθηκε
            truck.IsAvailable = true;

            return true;
        }

        public void PrintSummary()
        {
            Console.WriteLine("\n----- SUMMARY -----");
            Console.WriteLine($"Cities: {Cities.Count}");
            Console.WriteLine($"Customers: {Customers.Count}");
            Console.WriteLine($"Trucks: {Trucks.Count}");
            Console.WriteLine("-------------------\n");
        }
    }
}
