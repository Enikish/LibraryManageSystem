namespace LibraryManageSystem.stress.Scenarios;

/// <summary>
/// 归还并发 — 多人同时归还自己的借阅记录。
/// </summary>
public static class ReturnScenarios
{
    public static async Task RunAsync(List<StressUser> users, int concurrency)
    {
        Console.WriteLine($"[Return] {concurrency} 人并发归还...");
        Report.Reset();

        // TODO: 实现并发归还
        // 1. 筛选有借阅记录的用户
        // 2. 并发 POST /borrow/return/{recordId}

        Console.WriteLine("  ⏳ 待实现");
    }
}
