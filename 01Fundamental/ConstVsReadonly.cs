namespace DotNetLibrary._01Fundamental
{
    public class ConstVsReadonly
    {
        // A const field is a compile-time constant. Its value must be known when
        // the code is compiled, and it is implicitly static.
        public const int DaysInWeek = 7;
        public const string ApplicationName = "DotNetLibrary";
        private const decimal SalesTaxRate = 0.08m;

        // A readonly field is assigned at runtime, but it can only be assigned
        // during declaration or inside a constructor. It is not implicitly static.
        private readonly int _instanceId;
        private readonly DateTime _createdAt;

        // static readonly is one value shared by all instances. Unlike const, it
        // can be initialized at runtime.
        private static readonly DateTime ApplicationStartedAt = DateTime.UtcNow;

        public ConstVsReadonly(int instanceId)
        {
            _instanceId = instanceId;
            _createdAt = DateTime.UtcNow;
        }

        public static void RunExamples()
        {
            Console.WriteLine("Const versus readonly");
            Console.WriteLine(new string('=', 40));

            ExplainDefinitions();
            ShowConstExample();
            ShowReadonlyExample();
            ShowReadonlyReferenceExample();
            CompareConstAndReadonly();
            ExplainInvalidAssignments();
            Console.WriteLine();
        }

        private static void ExplainDefinitions()
        {
            Console.WriteLine("--- Definitions ---");
            Console.WriteLine("const: a compile-time constant; implicitly static and never changeable.");
            Console.WriteLine("readonly: a runtime value assigned once during declaration or construction.");
            Console.WriteLine("static readonly: one runtime value shared by every object instance.");
            Console.WriteLine();
        }

        private static void ShowConstExample()
        {
            Console.WriteLine("--- const example ---");

            // These values are substituted into the compiled code wherever they
            // are used. A const member can be accessed through the class name.
            Console.WriteLine($"Application: {ApplicationName}");
            Console.WriteLine($"Days in a week: {ConstVsReadonly.DaysInWeek}");
            Console.WriteLine($"Tax on 100: {100m * SalesTaxRate:C}");

            // These assignments do not compile because constants cannot change:
            // DaysInWeek = 8;
            // ApplicationName = "AnotherApplication";
            Console.WriteLine();
        }

        private static void ShowReadonlyExample()
        {
            Console.WriteLine("--- readonly example ---");

            var firstObject = new ConstVsReadonly(1);
            var secondObject = new ConstVsReadonly(2);

            Console.WriteLine($"First instance: {firstObject._instanceId}");
            Console.WriteLine($"First created at: {firstObject._createdAt:O}");
            Console.WriteLine($"Second instance: {secondObject._instanceId}");
            Console.WriteLine($"Second created at: {secondObject._createdAt:O}");
            Console.WriteLine($"Shared start time: {ApplicationStartedAt:O}");

            // These fields can no longer be assigned here. They are assigned in
            // the constructor and remain unchanged for the object's lifetime:
            // firstObject._instanceId = 3;
            // firstObject._createdAt = DateTime.UtcNow;
            Console.WriteLine();
        }

        private static void ShowReadonlyReferenceExample()
        {
            Console.WriteLine("--- readonly reference example ---");

            // readonly protects the reference, not the object referred to.
            var numbers = new ReadonlyCollectionHolder();
            numbers.Values.Add(10);
            numbers.Values.Add(20);

            Console.WriteLine($"Values after mutation: {string.Join(", ", numbers.Values)}");

            // This does not compile because the readonly reference cannot point
            // to a different List<int> after construction:
            // numbers.Values = new List<int>();
            Console.WriteLine();
        }

        private static void CompareConstAndReadonly()
        {
            Console.WriteLine("--- const versus readonly ---");
            Console.WriteLine("const value known: compile time");
            Console.WriteLine("readonly value known: runtime");
            Console.WriteLine("const assignment: declaration only");
            Console.WriteLine("readonly assignment: declaration or constructor");
            Console.WriteLine("const storage: implicitly static");
            Console.WriteLine("readonly storage: instance unless static readonly is used");
            Console.WriteLine("const valid types: built-in constants, enum, string, and null");
            Console.WriteLine("readonly valid types: any type, including DateTime and custom classes");
            Console.WriteLine();
        }

        private static void ExplainInvalidAssignments()
        {
            Console.WriteLine("--- Invalid assignment examples ---");

            // A const cannot use a runtime method or value:
            // public const DateTime Today = DateTime.UtcNow;
            // Use static readonly instead:
            Console.WriteLine($"Runtime date using static readonly: {ApplicationStartedAt:yyyy-MM-dd}");

            // readonly fields cannot be assigned from arbitrary methods after
            // construction. Properties with private setters are an alternative
            // when controlled changes are required later.
            Console.WriteLine("Readonly fields are fixed after construction.");
            Console.WriteLine();
        }

        private sealed class ReadonlyCollectionHolder
        {
            public readonly List<int> Values = new();
        }
    }
}
