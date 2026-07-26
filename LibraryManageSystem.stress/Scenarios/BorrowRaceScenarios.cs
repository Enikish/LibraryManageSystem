namespace LibraryManageSystem.stress.Scenarios;

/// <summary>
/// 借阅竞争 — 模拟多人同时借阅同一本书的同一副本。
/// TODO: 后端需要 Redis 分布式锁或 DB 行级锁防止超借。
/// </summary>
public static class BorrowRaceScenarios
{
    /// <summary>
    /// 对指定 bookCopyId 发起并发借阅。
    /// </summary>
    public static async Task RunAsync(List<StressUser> users, long bookCopyId, int concurrency)
    {
        Console.WriteLine($"[BorrowRace] {concurrency} 人同时借阅副本 {bookCopyId}...");
        Report.Reset();

        // TODO: 实现并发借阅逻辑
        // 1. 取前 concurrency 个用户
        // 2. 并发 POST /borrow/{bookCopyId}
        // 3. 统计成功数（期望 ≤ 1）

        Console.WriteLine("  ⏳ 待接入 Redis 锁后实现");
    }
}
