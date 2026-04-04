namespace FitnessSystem.Application.DTOs;

public class SubscriptionPlanDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int IncludedVisits { get; set; }
    public int DurationDays { get; set; }
    public bool AllowGroupTrainings { get; set; }
    public bool AllowIndividualTrainings { get; set; }
    public decimal Price { get; set; }
}

public class CreateSubscriptionPlanDto
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int IncludedVisits { get; set; }
    public int DurationDays { get; set; }
    public bool AllowGroupTrainings { get; set; } = true;
    public bool AllowIndividualTrainings { get; set; } = true;
    public decimal Price { get; set; }
}

public class SubscriptionDto
{
    public int Id { get; set; }
    public int ClientId { get; set; }
    public string ClientName { get; set; } = string.Empty;
    public int SubscriptionPlanId { get; set; }
    public string PlanName { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int RemainingVisits { get; set; }
    public bool IsActive { get; set; }
}

public class CreateSubscriptionDto
{
    public int ClientId { get; set; }
    public int SubscriptionPlanId { get; set; }
    public DateTime StartDate { get; set; }
}

