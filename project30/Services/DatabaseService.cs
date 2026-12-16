using SQLite;
using SQLiteNetExtensionsAsync.Extensions;
using project30.Models;
using project30.Models.DTOs;

namespace project30.Services;

public class DatabaseService : IDatabaseService
{
    private SQLiteAsyncConnection? _database;
    private readonly string _dbPath;

    public DatabaseService()
    {
        _dbPath = Constants.DatabasePath;
    }

    public DatabaseService(string dbPath)
    {
        _dbPath = dbPath;
    }

    private async Task InitDBAsync()
    {
        if (_database != null)
            return;

        _database = new SQLiteAsyncConnection(_dbPath, Constants.Flags);

        await _database.CreateTableAsync<User>();
        await _database.CreateTableAsync<UserProfile>();
        await _database.CreateTableAsync<Workout>();
        await _database.CreateTableAsync<WorkoutLog>();

        await SeedInitialDataAsync();
    }

    private async Task SeedInitialDataAsync()
    {
        if (_database is null) return;

        var admin = await _database.Table<User>().FirstOrDefaultAsync(u => u.Email == "admin@fit.co.il");
        if (admin is null)
        {
            await _database.InsertAsync(new User
            {
                FullName = "מנהל מערכת",
                Email = "admin@fit.co.il",
                Password = "Admin123!",
                Role = "Admin",
                IsBlocked = false
            });
        }

        if (await _database.Table<Workout>().CountAsync() == 0)
        {
            await _database.InsertAllAsync(new List<Workout>
            {
                new() { Title = "ריצת 2000 מטר בקצב גיבוש", Category = "ריצה", Difficulty = "גבוה", DayOfWeek = "ראשון", Description = "חימום 10 דקות + ריצת 2000 מטר מדידת זמן" },
                new() { Title = "ספרינטים בדיונה (11x30)", Category = "סיבולת", Difficulty = "גבוה", DayOfWeek = "שלישי", Description = "11 ספרינטים של 30 מטר בדיונה עם 45 שניות מנוחה" },
                new() { Title = "זחילות וצוקון עם שק 15 ק\"ג", Category = "כוח", Difficulty = "בינוני", DayOfWeek = "חמישי", Description = "זחילה 30 מטר + סבבי צוקון 30 מטר עם שק 15 ק\"ג" }
            });
        }
    }

    // --- משתמשים (Auth & Admin) ---
    public async Task<bool> RegisterUserAsync(User user)
    {
        await InitDBAsync();
        var existing = await _database!.Table<User>().FirstOrDefaultAsync(u => u.Email == user.Email);
        if (existing is not null) return false;

        await _database.InsertAsync(user);
        return true;
    }

    public async Task<User?> LoginAsync(string email, string password)
    {
        await InitDBAsync();
        return await _database!.Table<User>()
            .FirstOrDefaultAsync(u => u.Email == email && u.Password == password && !u.IsBlocked);
    }

    public async Task<User?> GetUserWithDetailsAsync(int userId)
    {
        await InitDBAsync();
        try
        {
            return await _database!.GetWithChildrenAsync<User>(userId, recursive: true);
        }
        catch (InvalidOperationException)
        {
            return null;
        }
    }

    public async Task<int> UpdateUserAsync(User user)
    {
        await InitDBAsync();
        return await _database!.UpdateAsync(user);
    }

    public async Task<List<User>> GetAllUsersAsync()
    {
        await InitDBAsync();
        return await _database!.Table<User>().OrderBy(u => u.FullName).ToListAsync();
    }

    // --- פרופיל מדדי כושר ---
    public async Task<UserProfile?> GetProfileByUserIdAsync(int userId)
    {
        await InitDBAsync();
        return await _database!.Table<UserProfile>().FirstOrDefaultAsync(p => p.UserId == userId);
    }

    public async Task SaveOrUpdateProfileAsync(UserProfile profile)
    {
        await InitDBAsync();
        profile.LastUpdated = DateTime.Now;
        if (profile.Id != 0)
            await _database!.UpdateAsync(profile);
        else
            await _database!.InsertAsync(profile);
    }

    // --- אימונים והיסטוריה ---
    public async Task<List<Workout>> GetWorkoutsAsync()
    {
        await InitDBAsync();
        return await _database!.Table<Workout>().OrderBy(w => w.DayOfWeek).ToListAsync();
    }

    public async Task<int> SaveWorkoutAsync(Workout workout)
    {
        await InitDBAsync();
        if (workout.Id != 0)
            return await _database!.UpdateAsync(workout);
        else
            return await _database!.InsertAsync(workout);
    }

    public async Task<int> DeleteWorkoutAsync(Workout workout)
    {
        await InitDBAsync();
        var logs = await _database!.Table<WorkoutLog>().Where(l => l.WorkoutId == workout.Id).ToListAsync();
        foreach (var log in logs)
        {
            await _database.DeleteAsync(log);
        }
        return await _database.DeleteAsync(workout);
    }

    public async Task MarkWorkoutDoneAsync(int userId, int workoutId)
    {
        await InitDBAsync();
        await _database!.InsertAsync(new WorkoutLog
        {
            UserId = userId,
            WorkoutId = workoutId,
            IsDone = true,
            CompletedDate = DateTime.Now
        });
    }

    public async Task<List<WorkoutLog>> GetUserLogsWithWorkoutsAsync(int userId)
    {
        await InitDBAsync();
        return await _database!.GetAllWithChildrenAsync<WorkoutLog>(l => l.UserId == userId);
    }

    // --- שאילתות מתקדמות ואגריגציות (JOIN, GROUP BY, COUNT, AVG) ---
    public async Task<List<WorkoutHistoryItem>> GetUserHistorySummaryAsync(int userId)
    {
        await InitDBAsync();
        string query = @"
            SELECT
                l.Id AS LogId,
                w.Title AS WorkoutTitle,
                w.Category AS Category,
                l.CompletedDate AS CompletedDate,
                l.IsDone AS IsDone
            FROM WorkoutLog l
            INNER JOIN Workout w ON l.WorkoutId = w.Id
            WHERE l.UserId = ?
            ORDER BY l.CompletedDate DESC;";

        return await _database!.QueryAsync<WorkoutHistoryItem>(query, userId);
    }

    public async Task<int> GetCompletedWorkoutsCountAsync(int userId)
    {
        await InitDBAsync();
        return await _database!.ExecuteScalarAsync<int>(
            "SELECT COUNT(*) FROM WorkoutLog WHERE UserId = ? AND IsDone = 1", userId);
    }

    public async Task<double> GetAverageRun2000Async()
    {
        await InitDBAsync();
        return await _database!.ExecuteScalarAsync<double>(
            "SELECT IFNULL(AVG(Run2000Seconds), 0) FROM UserProfile");
    }

    public async Task<List<CategoryCount>> GetWorkoutsCountByCategoryAsync()
    {
        await InitDBAsync();
        return await _database!.QueryAsync<CategoryCount>(
            "SELECT Category, COUNT(*) AS Total FROM Workout GROUP BY Category");
    }
}