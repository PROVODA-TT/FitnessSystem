namespace FitnessSystem.Application.DTOs;

/// <summary>
/// DTO для тренировочного занятия
/// </summary>
public class TrainingSessionDto
{
    public int Id { get; set; }
    public int TrainingTypeId { get; set; }
    public string TrainingTypeName { get; set; } = string.Empty;
    public int TrainerId { get; set; }
    public string TrainerName { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public TimeSpan Time { get; set; }
    public int Duration { get; set; }
    public bool IsGroup { get; set; }
    public int MaxParticipants { get; set; }
    public int CurrentParticipants { get; set; }
}

/// <summary>
/// DTO для создания/обновления тренировочного занятия
/// </summary>
public class CreateTrainingSessionDto
{
    public int TrainingTypeId { get; set; }
    public int TrainerId { get; set; }
    public DateTime Date { get; set; }
    public TimeSpan Time { get; set; }
    public int Duration { get; set; }
    public bool IsGroup { get; set; }
    public int MaxParticipants { get; set; }
}








