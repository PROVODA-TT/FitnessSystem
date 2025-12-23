using FitnessSystem.Application.DTOs;

namespace FitnessSystem.Application.Services;

/// <summary>
/// Интерфейс сервиса для работы с тренерами
/// </summary>
public interface ITrainerService
{
    Task<IEnumerable<TrainerDto>> GetAllTrainersAsync();
    Task<TrainerDto?> GetTrainerByIdAsync(int id);
    Task<TrainerDto> CreateTrainerAsync(CreateTrainerDto dto);
    Task<bool> UpdateTrainerAsync(int id, CreateTrainerDto dto);
    Task<bool> DeleteTrainerAsync(int id);
}








