using System.Runtime.CompilerServices;

namespace DotNetLibrary._11AsyncThreading
{
    public class AsyncsAwaits
    {
        public static async Task RunExamplesAsync()
        {
            Console.WriteLine("Async and await in .NET");
            Console.WriteLine(new string('=', 40));

            ExplainAsyncFundamentals();
            await ShowTaskResultsAsync();
            await ShowConcurrencyAsync();
            await ShowExceptionsAsync();
            await ShowCancellationAndTimeoutAsync();
            await ShowAsyncStreamAsync();
            await ShowValueTaskAsync();
            await ShowConfigureAwaitAsync();
            await ShowAsyncDisposalAsync();
            ExplainProductionRules();
        }

        private static void ExplainAsyncFundamentals()
        {
            Console.WriteLine("--- Async fundamentals ---");
            Console.WriteLine("async allows a method to use await and normally returns Task or Task<T>.");
            Console.WriteLine("await asynchronously waits for a task; it does not block the current thread.");
            Console.WriteLine("An async method runs synchronously until it reaches an incomplete await.");
            Console.WriteLine("The compiler rewrites an async method as a state machine that resumes later.");
            Console.WriteLine("Async I/O frees the calling thread while the operating system performs the I/O.");
            Console.WriteLine("async does not automatically create a thread and does not make CPU work faster.");
            Console.WriteLine();
        }

        private static async Task ShowTaskResultsAsync()
        {
            Console.WriteLine("--- Task, Task<T>, and completion ---");

            // Task represents completion without a result. Task<T> represents
            // completion plus a result. The caller should await both.
            await SaveAsync();
            int result = await AddAsync(20, 22);

            Task completedTask = Task.CompletedTask;
            Task<int> knownResult = Task.FromResult(42);

            Console.WriteLine($"Task<T> result: {result}");
            Console.WriteLine($"Completed task: {completedTask.IsCompleted}");
            Console.WriteLine($"Already completed result: {await knownResult}");
            Console.WriteLine();
        }

        private static async Task ShowConcurrencyAsync()
        {
            Console.WriteLine("--- Sequential versus concurrent async work ---");

            // Starting tasks before awaiting them allows independent operations
            // to overlap. Awaiting each call immediately would be sequential.
            Task<string> first = SimulateIoAsync("first", 80);
            Task<string> second = SimulateIoAsync("second", 80);
            string[] results = await Task.WhenAll(first, second);

            Console.WriteLine($"WhenAll results: {string.Join(", ", results)}");

            // WhenAny returns as soon as one task completes. The remaining tasks
            // continue unless they are cancelled explicitly.
            Task<string> fast = SimulateIoAsync("fast", 20);
            Task<string> slow = SimulateIoAsync("slow", 100);
            Task<string> firstCompleted = await Task.WhenAny(fast, slow);
            Console.WriteLine($"WhenAny first result: {await firstCompleted}");

            // Awaiting both tasks prevents the slower operation from becoming an
            // unobserved, abandoned operation.
            await Task.WhenAll(fast, slow);
            Console.WriteLine();
        }

        private static async Task ShowExceptionsAsync()
        {
            Console.WriteLine("--- Exceptions in async methods ---");

            // An exception is stored in the returned Task and is re-thrown at the
            // await point. Always observe tasks, especially tasks started in a loop.
            try
            {
                await FailAsync("The operation failed deliberately.");
            }
            catch (InvalidOperationException exception)
            {
                Console.WriteLine($"Caught at await: {exception.Message}");
            }

            Task firstFailure = FailAsync("First failure.");
            Task secondFailure = FailAsync("Second failure.");
            Task allFailures = Task.WhenAll(firstFailure, secondFailure);

            try
            {
                await allFailures;
            }
            catch (InvalidOperationException)
            {
                Console.WriteLine($"WhenAll exception count: {allFailures.Exception?.InnerExceptions.Count}");
            }

            Console.WriteLine("Avoid async void except for event handlers because its exceptions cannot be awaited.");
            Console.WriteLine();
        }

        private static async Task ShowCancellationAndTimeoutAsync()
        {
            Console.WriteLine("--- Cancellation and timeouts ---");

            using CancellationTokenSource cancellation = new();
            Task cancellableWork = LongOperationAsync(cancellation.Token);
            cancellation.CancelAfter(35);

            try
            {
                await cancellableWork;
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine("Operation cancelled cooperatively.");
            }

            try
            {
                await SimulateIoAsync("timeout", 100).WaitAsync(TimeSpan.FromMilliseconds(20));
            }
            catch (TimeoutException)
            {
                Console.WriteLine("Operation exceeded its timeout.");
            }

            Console.WriteLine("CancellationToken is a request; the operation must observe the token.");
            Console.WriteLine();
        }

        private static async Task ShowAsyncStreamAsync()
        {
            Console.WriteLine("--- IAsyncEnumerable and await foreach ---");

            // Async streams produce values over time without loading the complete
            // result into memory. WithCancellation passes cancellation downstream.
            using CancellationTokenSource cancellation = new();
            int count = 0;

            try
            {
                await foreach (int value in GenerateNumbersAsync(cancellation.Token))
                {
                    Console.Write($"{value} ");
                    if (++count == 3)
                    {
                        cancellation.Cancel();
                    }
                }
            }
            catch (OperationCanceledException)
            {
                Console.Write("(stream cancelled)");
            }

            Console.WriteLine();
            Console.WriteLine("IAsyncEnumerable is useful for paging, files, messages, and database streams.");
            Console.WriteLine();
        }

        private static async Task ShowValueTaskAsync()
        {
            Console.WriteLine("--- ValueTask ---");

            // ValueTask can avoid an allocation when the result is synchronously
            // available. It should normally be awaited once and not stored or reused.
            int cachedValue = await GetCachedValueAsync(true);
            int delayedValue = await GetCachedValueAsync(false);

            Console.WriteLine($"Synchronous ValueTask result: {cachedValue}");
            Console.WriteLine($"Asynchronous ValueTask result: {delayedValue}");
            Console.WriteLine("Use ValueTask only after measuring an allocation-sensitive hot path; Task is simpler by default.");
            Console.WriteLine();
        }

        private static async Task ShowConfigureAwaitAsync()
        {
            Console.WriteLine("--- ConfigureAwait ---");

            // ConfigureAwait(false) prevents capturing a synchronization context.
            // This is valuable in reusable library code. A console application has
            // no UI synchronization context, so there is no visible difference here.
            await Task.Delay(1).ConfigureAwait(false);
            Console.WriteLine("Library-style await completed without context capture.");
            Console.WriteLine("ASP.NET Core also has no request synchronization context by default.");
            Console.WriteLine();
        }

        private static async Task ShowAsyncDisposalAsync()
        {
            Console.WriteLine("--- IAsyncDisposable and await using ---");

            await using (AsyncResource resource = new())
            {
                await resource.UseAsync();
                Console.WriteLine("Asynchronous resource was used.");
            }

            Console.WriteLine("await using called DisposeAsync before leaving the scope.");
            Console.WriteLine();
        }

        private static void ExplainProductionRules()
        {
            Console.WriteLine("--- Production rules ---");
            Console.WriteLine("Use async all the way up the call chain; avoid .Result and .Wait().");
            Console.WriteLine("Do not use Task.Run for naturally asynchronous I/O.");
            Console.WriteLine("Use Task.Run selectively for CPU-bound work when offloading is appropriate.");
            Console.WriteLine("Pass CancellationToken through every cancellable layer.");
            Console.WriteLine("Use Task.WhenAll for independent work and limit unbounded concurrency.");
            Console.WriteLine("Observe every started task and avoid fire-and-forget work unless it is managed explicitly.");
            Console.WriteLine("Use retries only for transient failures and add backoff, jitter, and a total timeout.");
            Console.WriteLine();
        }

        private static async Task SaveAsync()
        {
            await Task.Delay(5);
        }

        private static async Task<int> AddAsync(int first, int second)
        {
            await Task.Delay(5);
            return first + second;
        }

        private static async Task<string> SimulateIoAsync(string name, int delayMilliseconds)
        {
            await Task.Delay(delayMilliseconds);
            return name;
        }

        private static async Task FailAsync(string message)
        {
            await Task.Yield();
            throw new InvalidOperationException(message);
        }

        private static async Task LongOperationAsync(CancellationToken cancellationToken)
        {
            for (int step = 0; step < 10; step++)
            {
                cancellationToken.ThrowIfCancellationRequested();
                await Task.Delay(15, cancellationToken);
            }
        }

        private static async IAsyncEnumerable<int> GenerateNumbersAsync(
            [EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            for (int number = 1; number <= 10; number++)
            {
                await Task.Delay(5, cancellationToken);
                yield return number;
            }
        }

        private static ValueTask<int> GetCachedValueAsync(bool isCached)
        {
            return isCached
                ? ValueTask.FromResult(42)
                : GetDelayedValueAsync();
        }

        private static async ValueTask<int> GetDelayedValueAsync()
        {
            await Task.Delay(5);
            return 43;
        }

        private sealed class AsyncResource : IAsyncDisposable
        {
            public async Task UseAsync()
            {
                await Task.Delay(5);
            }

            public async ValueTask DisposeAsync()
            {
                await Task.Delay(5);
            }
        }
    }
}
