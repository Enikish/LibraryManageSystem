using System.Collections.Concurrent;
using System.Diagnostics;

namespace LibraryManageSystem.stress;

public static class Report
{
    private static readonly ConcurrentBag<double> _latencies = new();
    private static int _successCount;
    private static int _failCount;

    public static void Reset()
    {
        _latencies.Clear();
        _successCount = 0;
        _failCount = 0;
    }

    public static async Task<T> Track<T>(Func<Task<T>> action)
    {
        var sw = Stopwatch.StartNew();
        try
        {
            var result = await action();
            Interlocked.Increment(ref _successCount);
            return result;
        }
        catch
        {
            Interlocked.Increment(ref _failCount);
            throw;
        }
        finally
        {
            sw.Stop();
            _latencies.Add(sw.ElapsedMilliseconds);
        }
    }

    public static void Print(string scenarioName)
    {
        var total = _successCount + _failCount;
        if (total == 0)
        {
            Console.WriteLine($"  [{scenarioName}] 无数据");
            return;
        }

        var sorted = _latencies.OrderBy(x => x).ToArray();
        var p50 = sorted[(int)(sorted.Length * 0.50)];
        var p95 = sorted[(int)(sorted.Length * 0.95)];
        var p99 = sorted[(int)(sorted.Length * 0.99)];
        var avg = sorted.Average();
        var max = sorted.Max();
        var min = sorted.Min();

        Console.WriteLine($"  [{scenarioName}]");
        Console.WriteLine($"    总请求: {total}  成功: {_successCount}  失败: {_failCount}  成功率: {_successCount * 100.0 / total:F1}%");
        Console.WriteLine($"    延迟(ms)  Avg: {avg:F1}  Min: {min}  Max: {max}  P50: {p50}  P95: {p95}  P99: {p99}");
        Console.WriteLine();
    }
}
