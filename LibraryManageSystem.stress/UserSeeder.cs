using System.Net.Http.Json;
using System.Text.Json;

namespace LibraryManageSystem.stress;

public static class UserSeeder
{
    private const string BaseUrl = "http://localhost:5062";
    private const int TotalUsers = 3000;
    private const int Concurrency = 50;
    private const string Password = "Test@123";

    public static async Task<List<StressUser>> SeedAsync()
    {
        var usersFile = Path.Combine(AppContext.BaseDirectory, "users.json");

        // 已有缓存直接读取
        if (File.Exists(usersFile))
        {
            Console.WriteLine($"[UserSeeder] 从缓存加载用户: {usersFile}");
            var cached = JsonSerializer.Deserialize<List<StressUser>>(File.ReadAllText(usersFile))!;
            Console.WriteLine($"[UserSeeder] 加载完成: {cached.Count} 个用户");
            return cached;
        }

        Console.WriteLine($"[UserSeeder] 开始注册 {TotalUsers} 个用户 (并发 {Concurrency})...");

        var users = new List<StressUser>();
        var semaphore = new SemaphoreSlim(Concurrency);
        var client = new HttpClient { BaseAddress = new Uri(BaseUrl), Timeout = TimeSpan.FromSeconds(30) };
        var lockObj = new object();
        var done = 0;

        var tasks = new List<Task>();
        for (int i = 0; i < TotalUsers; i++)
        {
            var idx = i;
            tasks.Add(Task.Run(async () =>
            {
                await semaphore.WaitAsync();
                try
                {
                    var userName = $"testuser{idx + 1:D4}";
                    var response = await client.PostAsJsonAsync("/auth/register",
                        new { userName, password = Password });

                    if (response.IsSuccessStatusCode)
                    {
                        var result = await response.Content.ReadFromJsonAsync<JsonElement>();
                        var userId = result.GetProperty("userId").GetInt64();
                        lock (lockObj)
                        {
                            users.Add(new StressUser(userId, userName, Password));
                            done++;
                        }
                    }
                    else
                    {
                        var err = await response.Content.ReadAsStringAsync();
                        // 用户已存在也算成功
                        if (err.Contains("Duplicate") || err.Contains("already"))
                        {
                            lock (lockObj)
                            {
                                users.Add(new StressUser(-1, $"testuser{idx + 1:D4}", Password));
                                done++;
                            }
                        }
                    }
                }
                catch
                {
                    // 跳过失败
                }
                finally
                {
                    semaphore.Release();
                }

                var current = Interlocked.Increment(ref done) - 1;
                if (current % 300 == 0 && current > 0)
                    Console.WriteLine($"[UserSeeder] 进度: {current}/{TotalUsers}");
            }));
        }

        await Task.WhenAll(tasks);

        // 保存缓存
        var json = JsonSerializer.Serialize(users);
        File.WriteAllText(usersFile, json);
        Console.WriteLine($"[UserSeeder] 注册完成: {users.Count} 个用户, 缓存已保存到 {usersFile}");

        return users;
    }
}
