namespace DotNetLibrary._01Fundamental
{
    public class Variables
    {
        // A variable is a named storage location with a compile-time type and a
        // current value. Run this method to see the main variable concepts used
        // in production C# and commonly discussed in interviews.
        public static void RunExamples()
        {
            ExplainDeclarationAndInitialization();
            ShowBuiltInTypesAndLiterals();
            ExplainVarAndDynamic();
            ExplainConstantsAndReadonly();
            ExplainScopeAndLifetime();
            ShowNullableVariables();
            ShowReferenceAndValueVariables();
            ShowRefOutAndInVariables();
            ShowTuplesDiscardsAndDeconstruction();
            ExplainConversionsAndBestPractices();
        }

        private static void ExplainDeclarationAndInitialization()
        {
            Console.WriteLine("--- Declaration, initialization, and assignment ---");

            int declared;                 // Declared, but not assigned yet.
            declared = 10;                // Initialized by the first assignment.
            declared = 20;                // Assigned a new value.
            int initialized = 30;         // Declared and initialized together.
            var inferred = 40;            // The compiler infers int, not a dynamic type.

            Console.WriteLine($"declared={declared}, initialized={initialized}, inferred={inferred}");
            Console.WriteLine("A local variable must be definitely assigned before it is read.");
            Console.WriteLine("A field receives a default value automatically; a local variable does not.");
            Console.WriteLine("Declaration creates the variable; assignment changes its stored value.");
            Console.WriteLine();
        }

        private static void ShowBuiltInTypesAndLiterals()
        {
            Console.WriteLine("--- Types and literals ---");

            bool isReady = true;
            char initial = 'C';
            string message = "C# variable";
            int count = 1_000_000;
            long largeCount = 9_000_000_000L;
            float ratio = 1.5F;
            double measurement = 1.5;
            decimal amount = 99.95M;
            byte flags = 0b_0000_0011;

            Console.WriteLine($"bool={isReady}, char={initial}, string={message}");
            Console.WriteLine($"int={count}, long={largeCount}, byte={flags}");
            Console.WriteLine($"float={ratio}, double={measurement}, decimal={amount}");
            Console.WriteLine("Suffixes such as L, F, and M tell the compiler the literal's intended type.");
            Console.WriteLine("Underscores improve numeric readability and do not change the value.");
            Console.WriteLine("Use decimal for base-10 financial calculations; double is usually used for measurements.");
            Console.WriteLine();
        }

        private static void ExplainVarAndDynamic()
        {
            Console.WriteLine("--- var and dynamic ---");

            var inferredNumber = 10;
            // inferredNumber = "text"; // Compile-time error: its type is int.

            dynamic dynamicValue = 10;
            dynamicValue = "text";       // Allowed; checked at runtime.
            Console.WriteLine($"var is statically typed as {inferredNumber.GetType().Name}.");
            Console.WriteLine($"dynamic currently contains {dynamicValue} ({dynamicValue.GetType().Name}).");

            object objectValue = "text";
            Console.WriteLine($"object requires a cast or pattern match: {(string)objectValue}");
            Console.WriteLine("Use var when the type is obvious or a long generic type would reduce readability.");
            Console.WriteLine("Use dynamic only when runtime binding is required; it removes compile-time safety.");
            Console.WriteLine();
        }

        private static void ExplainConstantsAndReadonly()
        {
            Console.WriteLine("--- const, readonly, and static readonly ---");

            const int maximumRetries = 3;
            Console.WriteLine($"const value: {maximumRetries}");

            Configuration configuration = new(60);
            Console.WriteLine($"readonly instance value: {configuration.TimeoutSeconds}");
            Console.WriteLine($"static readonly value: {Configuration.ProductName}");

            Console.WriteLine("const is compile-time, implicitly static, and must be assigned at declaration.");
            Console.WriteLine("readonly can be assigned at declaration or in an instance constructor.");
            Console.WriteLine("static readonly has one value per type and is initialized at runtime.");
            Console.WriteLine("A readonly reference cannot point to another object, but the referenced object may still be mutable.");
            Console.WriteLine();
        }

        private static void ExplainScopeAndLifetime()
        {
            Console.WriteLine("--- Scope, shadowing, and lifetime ---");

            int outerValue = 10;
            if (outerValue > 0)
            {
                int blockValue = 20;
                Console.WriteLine($"Outer variable in inner block: {outerValue}");
                Console.WriteLine($"Block variable in its scope: {blockValue}");
            }

            // blockValue is not accessible here because its scope ended at '}'.
            for (int index = 0; index < 1; index++)
            {
                Console.WriteLine($"Loop variable scope: {index}");
            }

            Console.WriteLine("Local scope is limited to a method/block; instance fields live with their object.");
            Console.WriteLine("Static fields live for the lifetime of the process or load context.");
            Console.WriteLine("Avoid shadowing a field or outer variable because it makes code harder to read.");
            Console.WriteLine();
        }

        private static void ShowNullableVariables()
        {
            Console.WriteLine("--- Nullable variables ---");

            int? optionalCount = null;
            optionalCount = 5;
            string? optionalName = null;

            int count = optionalCount ?? 0;
            string name = optionalName ?? "Unknown";
            Console.WriteLine($"Nullable value with fallback: {count}");
            Console.WriteLine($"Nullable reference with fallback: {name}");

            if (optionalCount.HasValue)
            {
                Console.WriteLine($"Value extracted safely: {optionalCount.Value}");
            }

            Console.WriteLine("int? is Nullable<int>, which adds a null state to a value type.");
            Console.WriteLine("string? is a nullable-reference annotation used by the compiler's flow analysis.");
            Console.WriteLine();
        }

        private static void ShowReferenceAndValueVariables()
        {
            Console.WriteLine("--- Value and reference variables ---");

            int first = 10;
            int second = first;
            second = 20;
            Console.WriteLine($"Value copy: first={first}, second={second}");

            Counter firstCounter = new(10);
            Counter secondCounter = firstCounter;
            secondCounter.Value = 20;
            Console.WriteLine($"Reference copy: first={firstCounter.Value}, second={secondCounter.Value}");
            Console.WriteLine($"Same object: {ReferenceEquals(firstCounter, secondCounter)}");
            Console.WriteLine("The variable's type determines its semantics; stack versus heap is an implementation detail.");
            Console.WriteLine();
        }

        private static void ShowRefOutAndInVariables()
        {
            Console.WriteLine("--- ref, out, and in ---");

            int number = 10;
            AddOne(ref number);
            Console.WriteLine($"ref can read and modify the caller variable: {number}");

            CreateValue(out int created);
            Console.WriteLine($"out does not require caller initialization: {created}");

            int readOnlyNumber = 20;
            PrintReadOnly(in readOnlyNumber);
            Console.WriteLine("in passes a variable by readonly reference; it cannot be reassigned by the method.");
            Console.WriteLine();
        }

        private static void ShowTuplesDiscardsAndDeconstruction()
        {
            Console.WriteLine("--- Tuples, discards, and deconstruction ---");

            (string Name, int Age) employee = ("Mina", 32);
            var (name, age) = employee;
            Console.WriteLine($"Tuple variables: {name}, {age}");

            var (_, statusCode) = GetResult();
            Console.WriteLine($"Discarded value; retained status: {statusCode}");
            Console.WriteLine("A discard (_) communicates that a returned value is intentionally unused.");
            Console.WriteLine();
        }

        private static void ExplainConversionsAndBestPractices()
        {
            Console.WriteLine("--- Conversion and best practices ---");

            int wholeNumber = 10;
            long widerNumber = wholeNumber;       // Implicit widening conversion.
            double fractionalNumber = (double)wholeNumber; // Explicit conversion for clarity.
            Console.WriteLine($"Conversions: {widerNumber}, {fractionalNumber}");

            Console.WriteLine("Give variables a meaningful name and the narrowest suitable scope.");
            Console.WriteLine("Prefer immutable variables where possible; use readonly fields for object state.");
            Console.WriteLine("Do not use dynamic to hide a type-design problem.");
            Console.WriteLine("Use checked conversions when overflow would be a data-integrity problem.");
            Console.WriteLine();
        }

        private static void AddOne(ref int value) => value++;

        private static void CreateValue(out int value) => value = 42;

        private static void PrintReadOnly(in int value) => Console.WriteLine($"in value: {value}");

        private static (string Name, int StatusCode) GetResult() => ("ignored", 200);

        private sealed class Counter(int value)
        {
            public int Value { get; set; } = value;
        }

        private sealed class Configuration(int timeoutSeconds)
        {
            public const string ProductName = "DotNetLibrary";
            public readonly int TimeoutSeconds = timeoutSeconds;
        }
    }
}
