using FitnessSystem.Infrastructure.Entities;

namespace FitnessSystem.Infrastructure.Data;

/// <summary>
/// Класс для инициализации базы данных тестовыми данными
/// </summary>
public static class DbInitializer
{
    public static void Initialize(FitnessDbContext context)
    {
        // Проверяем, есть ли уже данные
        if (context.Users.Any())
        {
            return; // База данных уже инициализирована
        }

        // Создаем типы тренировок
        var trainingTypes = new[]
        {
            new TrainingType { Name = "Йога", Description = "Групповые занятия йогой для всех уровней подготовки" },
            new TrainingType { Name = "Силовые тренировки", Description = "Индивидуальные силовые тренировки с тренером" },
            new TrainingType { Name = "Кардио", Description = "Групповые кардио-тренировки" },
            new TrainingType { Name = "Пилатес", Description = "Групповые занятия пилатесом" },
            new TrainingType { Name = "Кроссфит", Description = "Интенсивные групповые тренировки" }
        };

        context.TrainingTypes.AddRange(trainingTypes);
        context.SaveChanges();

        // Создаем пользователей-тренеров
        var trainers = new[]
        {
            new User { FullName = "Иван Петров", Email = "ivan.trainer@fitness.com", Role = "Trainer" },
            new User { FullName = "Мария Сидорова", Email = "maria.trainer@fitness.com", Role = "Trainer" },
            new User { FullName = "Алексей Иванов", Email = "alex.trainer@fitness.com", Role = "Trainer" }
        };

        context.Users.AddRange(trainers);
        context.SaveChanges();

        // Создаем тренеров
        var trainerProfiles = new[]
        {
            new Trainer { UserId = trainers[0].Id, Specialization = "Силовые тренировки, Кроссфит" },
            new Trainer { UserId = trainers[1].Id, Specialization = "Йога, Пилатес" },
            new Trainer { UserId = trainers[2].Id, Specialization = "Кардио, Функциональный тренинг" }
        };

        context.Trainers.AddRange(trainerProfiles);
        context.SaveChanges();

        // Создаем пользователей-клиентов
        var clients = new[]
        {
            new User { FullName = "Анна Смирнова", Email = "anna@example.com", Role = "Client" },
            new User { FullName = "Дмитрий Козлов", Email = "dmitry@example.com", Role = "Client" },
            new User { FullName = "Елена Волкова", Email = "elena@example.com", Role = "Client" },
            new User { FullName = "Сергей Новиков", Email = "sergey@example.com", Role = "Client" }
        };

        context.Users.AddRange(clients);
        context.SaveChanges();

        // Создаем клиентов
        var clientProfiles = new[]
        {
            new Client { UserId = clients[0].Id, Phone = "+7 (999) 111-22-33" },
            new Client { UserId = clients[1].Id, Phone = "+7 (999) 222-33-44" },
            new Client { UserId = clients[2].Id, Phone = "+7 (999) 333-44-55" },
            new Client { UserId = clients[3].Id, Phone = "+7 (999) 444-55-66" }
        };

        context.Clients.AddRange(clientProfiles);
        context.SaveChanges();

        // Создаем тренировочные занятия
        var today = DateTime.Today;
        var trainingSessions = new[]
        {
            new TrainingSession
            {
                TrainingTypeId = trainingTypes[0].Id, // Йога
                TrainerId = trainerProfiles[1].Id, // Мария Сидорова
                Date = today.AddDays(1),
                Time = new TimeSpan(10, 0, 0),
                Duration = 60,
                IsGroup = true,
                MaxParticipants = 15
            },
            new TrainingSession
            {
                TrainingTypeId = trainingTypes[1].Id, // Силовые тренировки
                TrainerId = trainerProfiles[0].Id, // Иван Петров
                Date = today.AddDays(1),
                Time = new TimeSpan(14, 0, 0),
                Duration = 90,
                IsGroup = false,
                MaxParticipants = 1
            },
            new TrainingSession
            {
                TrainingTypeId = trainingTypes[2].Id, // Кардио
                TrainerId = trainerProfiles[2].Id, // Алексей Иванов
                Date = today.AddDays(2),
                Time = new TimeSpan(18, 0, 0),
                Duration = 45,
                IsGroup = true,
                MaxParticipants = 20
            },
            new TrainingSession
            {
                TrainingTypeId = trainingTypes[3].Id, // Пилатес
                TrainerId = trainerProfiles[1].Id, // Мария Сидорова
                Date = today.AddDays(2),
                Time = new TimeSpan(19, 0, 0),
                Duration = 60,
                IsGroup = true,
                MaxParticipants = 12
            },
            new TrainingSession
            {
                TrainingTypeId = trainingTypes[4].Id, // Кроссфит
                TrainerId = trainerProfiles[0].Id, // Иван Петров
                Date = today.AddDays(3),
                Time = new TimeSpan(9, 0, 0),
                Duration = 60,
                IsGroup = true,
                MaxParticipants = 10
            }
        };

        context.TrainingSessions.AddRange(trainingSessions);
        context.SaveChanges();

        // Создаем записи на тренировки
        var enrollments = new[]
        {
            new Enrollment { ClientId = clientProfiles[0].Id, TrainingSessionId = trainingSessions[0].Id },
            new Enrollment { ClientId = clientProfiles[1].Id, TrainingSessionId = trainingSessions[0].Id },
            new Enrollment { ClientId = clientProfiles[2].Id, TrainingSessionId = trainingSessions[0].Id },
            new Enrollment { ClientId = clientProfiles[0].Id, TrainingSessionId = trainingSessions[1].Id },
            new Enrollment { ClientId = clientProfiles[3].Id, TrainingSessionId = trainingSessions[2].Id }
        };

        context.Enrollments.AddRange(enrollments);
        context.SaveChanges();
    }
}
