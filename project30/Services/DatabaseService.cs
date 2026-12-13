using project30.Models;
using SQLite;
using SQLiteNetExtensionsAsync.Extensions;

namespace project30.Services;

public class CategoryCount
{
    public string Category { get; set; } = string.Empty;
    public int Total { get; set; }
}

public class DatabaseService
{
    private SQLiteAsyncConnection? _db;

    private async Task InitAsync()
    {
        if (_db is not null)
            return;

        string dbPath = Path.Combine(FileSystem.AppDataDirectory, "project30.db3");
        _db = new SQLiteAsyncConnection(dbPath);

        await _db.CreateTableAsync<User>();
        await _db.CreateTableAsync<UserProfile>();
        await _db.CreateTableAsync<Workout>();
        await _db.CreateTableAsync<WorkoutLog>();

        await SeedInitialDataAsync();
    }

    private async Task SeedInitialDataAsync()
    {
        if (_db is null) return;

        // משתמש מנהל ברירת מחדל לבדיקות
        var admin = await _db.Table<User>().FirstOrDefaultAsync(u => u.Email == "admin@fit.co.il");
        if (admin is null)
        {
            await _db.InsertAsync(new User
            {
                FullName = "מנהל מערכת",
                Email = "admin@fit.co.il",
                Password = "Admin123!",
                Role = "Admin",
                IsBlocked = false
            });
        }

        // אימונים ראשוניים אם הטבלה ריקה
        if (await _db.Table<Workout>().CountAsync() == 0)
        {
            await _db.InsertAllAsync(new List<Workout>
            {
                new() { Title = "ריצת 2000 מטר בקצב גיבוש", Category = "ריצה", Difficulty = "גבוה", DayOfWeek = "ראשון", Description = "חימום 10 דקות + ריצת 2000 מטר מדידת זמן" },
                new() { Title = "ספרינטים בדיונה (11x30)", Category = "סיבולת", Difficulty = "גבוה", DayOfWeek = "שלישי", Description = "11 ספרינטים של 30 מטר בדיונה עם 45 שניות מנוחה" },
                new() { Title = "זחילות וצוקון עם שק 15 ק\"ג", Category = "כוח", Difficulty = "בינוני", DayOfWeek = "חמישי", Description = "זחילה 30 מטר + סבבי צוקון 30 מטר עם שק 15 ק\"ג" }
            });
        }
    }

    // --- ניהול משתמשים (Auth & Admin CRUD) ---
    public async Task<bool> RegisterUserAsync(User user)
    {
        await InitAsync();
        var existing = await _db!.Table<User>().FirstOrDefaultAsync(u => u.Email == user.Email);
        if (existing is not null) return false;

        await _db.InsertAsync(user);
        return true;
    }

    public async Task<User?> LoginAsync(string email, string password)
    {
        await InitAsync();
        return await _db!.Table<User>()
            .FirstOrDefaultAsync(u => u.Email == email && u.Password == password && !u.IsBlocked);
    }

    public async Task<User?> GetUserWithDetailsAsync(int userId)
    {
        await InitAsync();
        return await _db!.GetWithChildrenAsync<User>(userId, recursive: true);
    }

    public async Task<int> UpdateUserAsync(User user)
    {
        await InitAsync();
        return await _db!.UpdateAsync(user);
    }

    public async Task<List<User>> GetAllUsersAsync()
    {
        await InitAsync();
        return await _db!.Table<User>().ToListAsync();
    }

    // --- פרופיל מדדי כושר (Profile CRUD) ---
    public async Task<UserProfile?> GetProfileByUserIdAsync(int userId)
    {
        await InitAsync();
        return await _db!.Table<UserProfile>().FirstOrDefaultAsync(p => p.UserId == userId);
    }

    public async Task SaveOrUpdateProfileAsync(UserProfile profile)
    {
        await InitAsync();
        profile.LastUpdated = DateTime.Now;
        if (profile.Id == 0)
            await _db!.InsertAsync(profile);
        else
            await _db!.UpdateAsync(profile);
    }

    // --- אימונים והיסטוריה (Workouts CRUD + Extensions) ---
    public async Task<List<Workout>> GetWorkoutsAsync()
    {
        await InitAsync();
        return await _db!.Table<Workout>().ToListAsync();
    }

    public async Task<int> AddWorkoutAsync(Workout workout)
    {
        await InitAsync();
        return await _db!.InsertAsync(workout);
    }

    public async Task<int> DeleteWorkoutAsync(Workout workout)
    {
        await InitAsync();
        return await _db!.DeleteAsync(workout);
    }

    public async Task MarkWorkoutDoneAsync(int userId, int workoutId)
    {
        await InitAsync();
        await _db!.InsertAsync(new WorkoutLog
        {
            UserId = userId,
            WorkoutId = workoutId,
            IsDone = true,
            CompletedDate = DateTime.Now
        });
    }

    public async Task<List<WorkoutLog>> GetUserLogsWithWorkoutsAsync(int userId)
    {
        await InitAsync();
        return await _db!.GetAllWithChildrenAsync<WorkoutLog>(l => l.UserId == userId);
    }

    // --- שאילתות אגריגציה (COUNT / AVG / GROUP BY) ---
    public async Task<int> GetCompletedWorkoutsCountAsync(int userId)
    {
        await InitAsync();
        return await _db!.ExecuteScalarAsync<int>(
            "SELECT COUNT(*) FROM WorkoutLog WHERE UserId = ? AND IsDone = 1", userId);
    }

    public async Task<double> GetAverageRun2000Async()
    {
        await InitAsync();
        return await _db!.ExecuteScalarAsync<double>(
            "SELECT IFNULL(AVG(Run2000Seconds), 0) FROM UserProfile");
    }

    public async Task<List<CategoryCount>> GetWorkoutsCountByCategoryAsync()
    {
        await InitAsync();
        return await _db!.QueryAsync<CategoryCount>(
            "SELECT Category, COUNT(*) AS Total FROM Workout GROUP BY Category");
    }
}