using FitnessSystem.Application.DTOs;

namespace FitnessSystem.Application.Services;

/// <summary>
/// Интерфейс сервиса для работы с записями на тренировки
/// </summary>
public interface IEnrollmentService
{
    Task<IEnumerable<EnrollmentDto>> GetAllEnrollmentsAsync();
    Task<IEnumerable<EnrollmentDto>> GetEnrollmentsByClientIdAsync(int clientId);
    Task<IEnumerable<EnrollmentDto>> GetEnrollmentsByTrainingSessionIdAsync(int trainingSessionId);
    Task<EnrollmentDto?> GetEnrollmentByIdAsync(int id);
    Task<EnrollmentDto> CreateEnrollmentAsync(CreateEnrollmentDto dto);
    Task<EnrollmentDto> EnrollClientAsync(int clientId, int trainingSessionId);
    Task<bool> DeleteEnrollmentAsync(int id);
    Task<bool> CancelEnrollmentAsync(int id, TimeSpan? minTimeBeforeStart = null);
    Task<bool> CancelEnrollmentByClientAndSessionAsync(int clientId, int trainingSessionId, TimeSpan? minTimeBeforeStart = null);
}








