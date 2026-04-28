using System;
using System.Collections.Generic;

namespace EmfuleniMunicipality
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Welcome to Emfuleni Municipality Service Desk ===");

            // Step 1: Capture residents
            Console.Write("How many residents do you want to register? ");
            int residentCount = int.Parse(Console.ReadLine());

            List<Resident> residents = new List<Resident>();

            for (int i = 0; i < residentCount; i++)
            {
                Console.WriteLine($"\n--- Resident {i + 1} ---");

                Console.Write("Name: ");
                string name = Console.ReadLine();

                Console.Write("Address: ");
                string address = Console.ReadLine();

                Console.Write("Account Number: ");
                string accountNumber = Console.ReadLine();

                Console.Write("Monthly Utility Usage (kWh or litres): ");
                double usage = double.Parse(Console.ReadLine());

                residents.Add(new Resident(name, address, accountNumber, usage));
            }

            // Step 2: Capture service requests
            Console.Write("\nHow many service requests do you want to log? ");
            int requestCount = int.Parse(Console.ReadLine());

            List<ServiceRequest> requests = new List<ServiceRequest>();

            for (int i = 0; i < requestCount; i++)
            {
                Console.WriteLine($"\n--- Service Request {i + 1} ---");

                Console.Write($"Select resident by number (1 to {residents.Count}): ");
                int residentIndex = int.Parse(Console.ReadLine()) - 1;
                Resident selectedResident = residents[residentIndex];

                Console.Write("Request type (e.g., Water Outage, Burst Pipe): ");
                string type = Console.ReadLine();

                Console.Write("Priority Level (1-5): ");
                int priority = int.Parse(Console.ReadLine());

                Console.Write("Severity Level (1-10): ");
                int severity = int.Parse(Console.ReadLine());

                Console.Write("Estimated Resolution Hours: ");
                double hours = double.Parse(Console.ReadLine());

                requests.Add(new ServiceRequest(selectedResident, type, priority, severity, hours));
            }

            // Step 3 & 4: Display queue and process requests
            UtilitiesManager manager = new UtilitiesManager();
            bool allProcessed = false;

            while (!allProcessed)
            {
                manager.DisplayQueue(requests);

                bool anyPending = false;
                foreach (var r in requests)
                    if (!r.IsProcessed) { anyPending = true; break; }

                if (!anyPending) break;

                Console.Write("\nEnter request number to process (or 0 to stop): ");
                int choice = int.Parse(Console.ReadLine());

                if (choice == 0) break;

                int index = choice - 1;
                if (index >= 0 && index < requests.Count && !requests[index].IsProcessed)
                {
                    // Step 5: Generate report
                    manager.GenerateReport(requests[index]);
                    requests[index].IsProcessed = true;
                }
                else
                {
                    Console.WriteLine("Invalid selection or request already processed.");
                }

                allProcessed = true;
                foreach (var r in requests)
                    if (!r.IsProcessed) { allProcessed = false; break; }
            }

            // Step 6: Final summary
            manager.PrintFinalSummary(requests);

            Console.WriteLine("\nThank you for using the Emfuleni Municipality Service Desk.");
            Console.ReadKey();
        }
    }
}