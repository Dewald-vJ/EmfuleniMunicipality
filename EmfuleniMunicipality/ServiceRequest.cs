using System;

namespace EmfuleniMunicipality
{
    public class ServiceRequest
    {
        public Resident AssignedResident { get; set; }
        public string RequestType { get; set; }
        public int PriorityLevel { get; set; }
        public int SeverityLevel { get; set; }
        public double EstimatedResolutionHours { get; set; }
        public bool IsProcessed { get; set; }

        public ServiceRequest(Resident resident, string requestType, int priorityLevel,
                              int severityLevel, double estimatedResolutionHours)
        {
            AssignedResident = resident;
            RequestType = requestType;
            PriorityLevel = priorityLevel;
            SeverityLevel = severityLevel;
            EstimatedResolutionHours = estimatedResolutionHours;
            IsProcessed = false;
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"Resident: {AssignedResident.Name}");
            Console.WriteLine($"Request Type: {RequestType}");
            Console.WriteLine($"Priority Level (1-5): {PriorityLevel}");
            Console.WriteLine($"Severity Level (1-10): {SeverityLevel}");
            Console.WriteLine($"Estimated Resolution Hours: {EstimatedResolutionHours}");
        }
    }
}