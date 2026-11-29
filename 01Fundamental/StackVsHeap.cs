namespace DotNetLibrary._01Fundamental
{
    public class StackVsHeap
    {
        public static void RunExamples()
        {
            Console.WriteLine("Stack versus heap in .NET");
            Console.WriteLine(new string('=', 40));

            ExplainMemoryAreas();
            ShowValueAndReferenceSemantics();
            ShowStructAndArrayStorage();
            ShowBoxingAndHeapAllocation();
            ShowGarbageCollection();
            ShowClosuresAndAsyncState();
            ExplainPerformanceAndMisconceptions();
            Console.WriteLine();
        }

        private static void ExplainMemoryAreas()
        {
            Console.WriteLine("--- Stack and managed heap ---");
            Console.WriteLine("Each thread has a call stack containing stack frames for active method calls.");
            Console.WriteLine("A frame contains parameters, local data, and the return address for that call.");
            Console.WriteLine("The managed heap stores objects whose lifetime is managed by the garbage collector.");
            Console.WriteLine("The stack is automatically released when a method returns.");
            Console.WriteLine("Heap objects remain until they are unreachable and a GC collection reclaims them.");
            Console.WriteLine("The stack is per-thread; the managed heap is shared by threads in a process.");
            Console.WriteLine("These are implementation concepts, not guarantees that every value type lives on the stack.");
            Console.WriteLine();
        }

        private static void ShowValueAndReferenceSemantics()
        {
            Console.WriteLine("--- Value and reference semantics ---");

            int originalNumber = 10;
            int copiedNumber = originalNumber;
            copiedNumber = 20;

            Console.WriteLine($"Value copy: original={originalNumber}, copy={copiedNumber}");

            Person firstReference = new("First");
            Person secondReference = firstReference;
            secondReference.Name = "Changed through second reference";

            Console.WriteLine($"Reference copy: first={firstReference.Name}");
            Console.WriteLine($"Same object: {ReferenceEquals(firstReference, secondReference)}");

            // A reference variable stores a reference. Assigning it copies the
            // reference, not the object. Both variables can reach the same object.
            ReplaceReference(ref firstReference);
            Console.WriteLine($"After replacing reference: {firstReference.Name}");
            Console.WriteLine($"Second reference still points to: {secondReference.Name}");
            Console.WriteLine();
        }

        private static void ShowStructAndArrayStorage()
        {
            Console.WriteLine("--- Structs, arrays, and actual storage ---");

            // A struct is a value type, but its storage depends on its context.
            // A local may be kept in a register or stack frame by the JIT.
            Coordinates localCoordinates = new(1, 2);

            // Struct elements are stored inline inside an array object on the heap.
            Coordinates[] coordinates = { new(3, 4), new(5, 6) };
            coordinates[0].X = 99;

            Console.WriteLine($"Local struct: {localCoordinates}");
            Console.WriteLine($"Struct in heap array: {coordinates[0]}");
            Console.WriteLine("A value type can therefore exist in a stack frame, an object, an array, or a register.");

            // A class variable is a reference. The Person object itself is on the
            // managed heap, while the reference may be held in a local stack slot.
            Person person = new("Heap object");
            Console.WriteLine($"Class object: {person.Name}");
            Console.WriteLine();
        }

        private static void ShowBoxingAndHeapAllocation()
        {
            Console.WriteLine("--- Boxing and heap allocation ---");

            int number = 42;
            object boxedNumber = number;
            number = 100;

            // Boxing copies the value into an object on the managed heap. Changing
            // the original value does not change the boxed copy.
            Console.WriteLine($"Original value: {number}");
            Console.WriteLine($"Boxed value: {boxedNumber}");
            Console.WriteLine($"Box runtime type: {boxedNumber.GetType().Name}");

            // Generic collections avoid the boxing required by non-generic object
            // collections when storing value types.
            var genericValues = new List<int> { 1, 2, 3 };
            var objectValues = new List<object> { 1, 2, 3 };

            Console.WriteLine($"Generic collection first type: {genericValues[0].GetType().Name}");
            Console.WriteLine($"Object collection first type: {objectValues[0].GetType().Name}");
            Console.WriteLine("Prefer generic APIs for value types to reduce boxing allocations.");
            Console.WriteLine();
        }

        private static void ShowGarbageCollection()
        {
            Console.WriteLine("--- Garbage collection ---");

            object shortLivedObject = new byte[1_000];
            object largeObject = new byte[100_000];

            Console.WriteLine($"Small object GC generation: {GC.GetGeneration(shortLivedObject)}");
            Console.WriteLine($"Large object GC generation: {GC.GetGeneration(largeObject)}");
            Console.WriteLine($"Allocated managed memory: {GC.GetTotalMemory(false):N0} bytes");

            // The GC is generational: Gen 0 is for new short-lived objects, Gen 1
            // is an intermediate generation, and Gen 2 holds long-lived objects.
            // Large Object Heap allocations are commonly collected with Gen 2.
            Console.WriteLine("Gen 0: new short-lived objects");
            Console.WriteLine("Gen 1: survivors of a Gen 0 collection");
            Console.WriteLine("Gen 2: long-lived objects and commonly the LOH");
            Console.WriteLine("The LOH is used for large allocations and is not compacted in every collection.");

            // Dropping references makes objects eligible for collection. It does
            // not force immediate destruction or guarantee an immediate GC.
            shortLivedObject = null!;
            largeObject = null!;
            Console.WriteLine("Objects become collectible when no reachable references remain.");
            Console.WriteLine();
        }

        private static void ShowClosuresAndAsyncState()
        {
            Console.WriteLine("--- Closures and async state ---");

            int capturedValue = 10;
            Func<int> readCapturedValue = () => capturedValue;
            capturedValue = 20;

            // A closure may move captured locals into a compiler-generated object
            // on the heap so they survive after the original method scope changes.
            Console.WriteLine($"Captured value: {readCapturedValue()}");

            Console.WriteLine("An async method's locals may be moved into a state machine object when it suspends.");
            Console.WriteLine("Do not assume every local in async code is stack-only or that await always uses a new thread.");
            Console.WriteLine();
        }

        private static void ExplainPerformanceAndMisconceptions()
        {
            Console.WriteLine("--- Performance and misconceptions ---");
            Console.WriteLine("Stack allocation is cheap, but heap allocation is not automatically bad.");
            Console.WriteLine("The JIT can keep values in registers, eliminate allocations, or optimize representations.");
            Console.WriteLine("A class object is not necessarily expensive; object size and allocation frequency matter.");
            Console.WriteLine("A struct is not always faster; large structs can be expensive to copy.");
            Console.WriteLine("GC handles managed objects, but unmanaged resources still need Dispose or SafeHandle.");
            Console.WriteLine("Pinned objects cannot move during pinning and can increase GC fragmentation.");
            Console.WriteLine("StackOverflowException is caused by excessive stack use, commonly unbounded recursion.");
            Console.WriteLine("Use profiling and allocation measurements instead of relying on stack-versus-heap assumptions.");
            Console.WriteLine();
        }

        private static void ReplaceReference(ref Person person)
        {
            person = new Person("New heap object");
        }

        private struct Coordinates(int x, int y)
        {
            public int X { get; set; } = x;
            public int Y { get; set; } = y;

            public override string ToString() => $"({X}, {Y})";
        }

        private sealed class Person(string name)
        {
            public string Name { get; set; } = name;
        }
    }
}
