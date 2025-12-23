-- Скрипт для просмотра базы данных FitnessSystemDb
-- Использование: sqlcmd -S "(localdb)\MSSQLLocalDB" -d FitnessSystemDb -i ViewDatabase.sql

-- Просмотр всех таблиц
SELECT TABLE_NAME 
FROM INFORMATION_SCHEMA.TABLES 
WHERE TABLE_TYPE = 'BASE TABLE'
ORDER BY TABLE_NAME;

-- Просмотр пользователей
SELECT '=== USERS ===' AS Info;
SELECT Id, FullName, Email, Role FROM Users;

-- Просмотр тренеров
SELECT '=== TRAINERS ===' AS Info;
SELECT t.Id, u.FullName, t.Specialization 
FROM Trainers t
INNER JOIN Users u ON t.UserId = u.Id;

-- Просмотр клиентов
SELECT '=== CLIENTS ===' AS Info;
SELECT c.Id, u.FullName, u.Email, c.Phone 
FROM Clients c
INNER JOIN Users u ON c.UserId = u.Id;

-- Просмотр типов тренировок
SELECT '=== TRAINING TYPES ===' AS Info;
SELECT Id, Name, Description FROM TrainingTypes;

-- Просмотр тренировочных занятий
SELECT '=== TRAINING SESSIONS ===' AS Info;
SELECT 
    ts.Id,
    tt.Name AS TrainingType,
    u.FullName AS TrainerName,
    ts.Date,
    ts.Time,
    ts.Duration,
    ts.IsGroup,
    ts.MaxParticipants
FROM TrainingSessions ts
INNER JOIN TrainingTypes tt ON ts.TrainingTypeId = tt.Id
INNER JOIN Trainers tr ON ts.TrainerId = tr.Id
INNER JOIN Users u ON tr.UserId = u.Id
ORDER BY ts.Date, ts.Time;

-- Просмотр записей на тренировки
SELECT '=== ENROLLMENTS ===' AS Info;
SELECT 
    e.Id,
    u1.FullName AS ClientName,
    tt.Name AS TrainingType,
    ts.Date,
    ts.Time
FROM Enrollments e
INNER JOIN Clients c ON e.ClientId = c.Id
INNER JOIN Users u1 ON c.UserId = u1.Id
INNER JOIN TrainingSessions ts ON e.TrainingSessionId = ts.Id
INNER JOIN TrainingTypes tt ON ts.TrainingTypeId = tt.Id
ORDER BY ts.Date, ts.Time;








