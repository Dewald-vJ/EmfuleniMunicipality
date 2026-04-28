using System;
using System.Collections.Generic;

namespace EmfuleniMunicipality
{
    public class UtilitiesManager
    {
        public double CalculateUrgencyScore(ServiceRequest request)
        {
            return (request.PriorityLevel * 10) + (request.SeverityLevel * 2);
        }

        public double CalculateAdjustedResolution(ServiceRequest request)
        {
            double urgency = CalculateUrgencyScore(request);
            return request.EstimatedResolutionHours - (urgency / 100.0);
        }

        public double CalculateHouseholdImpact(ServiceRequest request)
        {
            return request.AssignedResident.MonthlyUtilityUsage * request.PriorityLevel * 0.8;
        }

        public void GenerateReport(ServiceRequest request)
        {
            double urgency = CalculateUrgencyScore(request);
            double adjustedRes = CalculateAdjustedResolution(request);
            double householdImpact = CalculateHouseholdImpact(request);

            Console.WriteLine();
            Console.WriteLine("==== Service Report ====");
            Console.WriteLine($"Resident: {request.AssignedResident.Name}");
            Console.WriteLine($"Service Type: {request.RequestType}");
            Console.WriteLine($"Urgency Score: {urgency:F0}");
            Console.WriteLine($"Adjusted Resolution: {adjustedRes:F0} hours");
            Console.WriteLine($"Household Impact Score: {householdImpact:F2}");
        }

        public void DisplayQueue(List<ServiceRequest> requests)
        {
            Console.WriteLine();
            Console.WriteLine("==== Pending Service Request Queue ====");
            bool anyPending = false;

            for (int i = 0; i < requests.Count; i++)
            {
                if (!requests[i].IsProcessed)
                {
                    anyPending = true;
                    double urgency = CalculateUrgencyScore(requests[i]);
                    Console.WriteLine($"[{i + 1}] Resident: {requests[i].AssignedResident.Name} " +
                                      $"| Type: {requests[i].RequestType} " +
                                      $"| Urgency Score: {urgency:F0}");
                }
            }

            if (!anyPending)
                Console.WriteLine("No pending requests.");
        }

        public void PrintFinalSummary(List<ServiceRequest> requests)
        {
            Console.WriteLine();
            Console.WriteLine("==== FINAL MUNICIPAL SUMMARY ====");

            ServiceRequest highest = null;
            double highestScore = double.MinValue;

            foreach (var req in requests)
            {
                if (req.IsProcessed)
                {
                    double score = CalculateUrgencyScore(req);
                    Console.WriteLine($"Resolved: {req.AssignedResident.Name} - {req.RequestType} (Score: {score:F0})");

                    if (score > highestScore)
                    {
                        highestScore = score;
                        highest = req;
                    }
                }
            }

            if (highest != null)
            {
                Console.WriteLine();
                Console.WriteLine("Highest Priority Issue:");
                Console.WriteLine($"Resident: {highest.AssignedResident.Name}");
                Console.WriteLine($"Service Type: {highest.RequestType}");
                Console.WriteLine($"Urgency Score: {highestScore:F0}");
                Console.WriteLine($"Adjusted Resolution: {CalculateAdjustedResolution(highest):F0} hours");
                Console.WriteLine($"Household Impact Score: {CalculateHouseholdImpact(highest):F2}");
            }
        }
    }
}