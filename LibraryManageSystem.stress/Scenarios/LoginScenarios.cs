using System.Net.Http.Json;
using System.Text.Json;

namespace LibraryManageSystem.stress.Scenarios;

public static class LoginScenarios
{
    private const string BaseUrl = "http://localhost:5062";

    /// <summary>
    /// 并发登录，返回带 token 的用户列表。
    /// TODO: 接入 RabbitMQ 后改造为通过消息队列收集结果。
    /// </summary>
    public static async Task<List<StressUser>> RunAsync(List<StressUser> users, int concurrency)
    {
        Console.WriteLine($"[Login] 开始并发登录 {users.Count} 个用户 (并发 {concurrency})...");
        Report.Reset();

        var semaphore = new SemaphoreSlim(concurrency);
        var client = new HttpClient { BaseAddress = new Uri(BaseUrl), Timeout = TimeSpan.FromSeconds(30) };
        var done = 0;

        var tasks = users.Select(async user =>
        {
            await semaphore.WaitAsync();
            try
            {
                await Report.Track(async () =>
                {
                    var response = await client.PostAsJsonAsync("/auth/login",
                        new { userName = user.UserName, password = user.Password });

                    response.EnsureSuccessStatusCode();
                    var json = await response.Content.ReadFromJsonAsync<JsonElement>();
                    var token = json.GetProperty("token").GetString()!;
                    var userId = json.GetProperty("userId").GetInt64();

                    user = user with { Token = token, UserId = userId };
                    return user;
                });
            }
            catch { /* tracked by Report */ }
            finally
            {
                semaphore.Release();
            }

            var current = Interlocked.Increment(ref done);
            if (current % 500 == 0)
                Console.WriteLine($"[Login] 进度: {current}/{users.Count}");
        });

        await Task.WhenAll(tasks);
        Report.Print("登录并发");
        return users;
    }
}
