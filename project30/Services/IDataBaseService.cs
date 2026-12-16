using project30.Models;
using project30.Models.DTOs;

namespace project30.Services;

public interface IDatabaseService
{
    // משתמשים (Auth & Admin)
    Task<bool> RegisterUserAsync(User user);
    Task<User?> LoginAsync(string email, string password);
    Task<User?> GetUserWithDetailsAsync(int userId);
    Task<int> UpdateUserAsync(User user);
    Task<List<User>> GetAllUsersAsync();

    // פרופיל מדדי כושר
    Task<UserProfile?> GetProfileByUserIdAsync(int userId);
    Task SaveOrUpdateProfileAsync(UserProfile profile);

    // אימונים והיסטוריה
    Task<List<Workout>> GetWorkoutsAsync();
    Task<int> SaveWorkoutAsync(Workout workout);
    Task<int> DeleteWorkoutAsync(Workout workout);
    Task MarkWorkoutDoneAsync(int userId, int workoutId);
    Task<List<WorkoutLog>> GetUserLogsWithWorkoutsAsync(int userId);

    // שאילתות מתקדמות ואגריגציות (JOIN, GROUP BY, COUNT, AVG)
    Task<List<WorkoutHistoryItem>> GetUserHistorySummaryAsync(int userId);
    Task<int> GetCompletedWorkoutsCountAsync(int userId);
    Task<double> GetAverageRun2000Async();
    Task<List<CategoryCount>> GetWorkoutsCountByCategoryAsync();
}