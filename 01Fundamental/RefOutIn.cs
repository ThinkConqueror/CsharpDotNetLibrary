namespace DotNetLibrary._01Fundamental
{
    public class RefOutIn
    {
        public static void RunExamples()
        {
            Console.WriteLine("ref, out, and in parameters");
            Console.WriteLine(new string('=', 40));

            ExplainDefinitions();
            ShowRefParameters();
            ShowOutParameters();
            ShowInParameters();
            ShowReferenceTypesWithRef();
            ShowRefReturnsAndLocals();
            ShowSpanExample();
            ExplainRulesAndGuidance();
            Console.WriteLine();
        }

        private static void ExplainDefinitions()
        {
            Console.WriteLine("--- Definitions ---");
            Console.WriteLine("ref: passes an existing variable by reference; the method can read and replace it.");
            Console.WriteLine("out: passes a storage location for a method to assign; the caller need not initialize it.");
            Console.WriteLine("in: passes a readonly reference; the method can read but cannot change the value.");
            Console.WriteLine("These modifiers affect parameter passing, not whether a type is a value or reference type.");
            Console.WriteLine();
        }

        private static void ShowRefParameters()
        {
            Console.WriteLine("--- ref parameters ---");

            int number = 10;
            AddTen(ref number);
            Console.WriteLine($"Value after ref method: {number}");

            int first = 1;
            int second = 2;
            Swap(ref first, ref second);
            Console.WriteLine($"After swap: first={first}, second={second}");

            // A ref argument must be initialized and the caller must use ref.
            // int uninitialized;
            // AddTen(ref uninitialized); // Does not compile.
            // AddTen(number);           // Does not compile: ref is required.
            Console.WriteLine("ref is useful when a method must update the caller's variable.");
            Console.WriteLine();
        }

        private static void ShowOutParameters()
        {
            Console.WriteLine("--- out parameters ---");

            // The caller does not initialize the variable, but must use out.
            if (TryDivide(20, 4, out int quotient, out int remainder))
            {
                Console.WriteLine($"Quotient: {quotient}, remainder: {remainder}");
            }

            // TryParse is the standard .NET example of out. It returns success
            // separately from the parsed value and does not throw for bad input.
            if (int.TryParse("123", out int parsedNumber))
            {
                Console.WriteLine($"Parsed number: {parsedNumber}");
            }

            if (!int.TryParse("not a number", out int failedNumber))
            {
                Console.WriteLine($"Parsing failed; out value is {failedNumber}");
            }

            // Every normal path in an out method must assign every out parameter.
            Console.WriteLine("out is appropriate when a method returns a status plus one or more values.");
            Console.WriteLine();
        }

        private static void ShowInParameters()
        {
            Console.WriteLine("--- in parameters ---");

            LargeMeasurement measurement = new(12.5, 30.75, 4.25);
            PrintMeasurement(in measurement);

            // The in keyword may be omitted at the call site. The parameter is
            // still readonly inside the method.
            PrintMeasurement(measurement);

            // PrintMeasurement cannot assign to measurement because it is an in
            // parameter. The following would not compile inside that method:
            // measurement.Width = 100;
            Console.WriteLine("in is useful for large value types when mutation is not allowed.");
            Console.WriteLine();
        }

        private static void ShowReferenceTypesWithRef()
        {
            Console.WriteLine("--- Reference types and ref ---");

            // A normal class argument is passed by value, but the copied value is
            // a reference. The method can mutate the same object.
            Person person = new("Before");
            RenamePerson(person, "Mutated object");
            Console.WriteLine($"Normal class parameter mutation: {person.Name}");

            // ref Person allows the method to replace which object the caller's
            // variable references, not just mutate the existing object.
            ReplacePerson(ref person, "Replaced reference");
            Console.WriteLine($"ref class parameter replacement: {person.Name}");

            Console.WriteLine("ref changes the caller's variable; it does not merely mean a reference type.");
            Console.WriteLine();
        }

        private static void ShowRefReturnsAndLocals()
        {
            Console.WriteLine("--- ref returns and ref locals ---");

            int[] scores = { 50, 75, 90 };
            ref int highestScore = ref FindHighest(scores);
            highestScore += 5;

            Console.WriteLine($"Array after changing ref local: {string.Join(", ", scores)}");

            ref readonly int readOnlyScore = ref FindHighestReadOnly(scores);
            Console.WriteLine($"Read-only ref return: {readOnlyScore}");

            // A ref local aliases the original array element. A normal local would
            // receive a copy and changing it would not change the array.
            Console.WriteLine("ref returns avoid copying and can expose a storage location deliberately.");
            Console.WriteLine();
        }

        private static void ShowSpanExample()
        {
            Console.WriteLine("--- ref with Span<T> ---");

            int[] values = { 1, 2, 3 };
            Span<int> span = values;
            ref int first = ref span[0];
            first = 99;

            Console.WriteLine($"Array changed through Span ref: {string.Join(", ", values)}");
            Console.WriteLine("Span<T> uses ref-like access without allocating a separate collection.");
            Console.WriteLine("Span<T> cannot be stored on the heap or used across an await boundary.");
            Console.WriteLine();
        }

        private static void ExplainRulesAndGuidance()
        {
            Console.WriteLine("--- Rules and guidance ---");
            Console.WriteLine("ref arguments must be initialized before the call and use ref at the call site.");
            Console.WriteLine("out arguments do not need initialization, but the method must assign them.");
            Console.WriteLine("in arguments are readonly; use them mainly for large structs after measuring performance.");
            Console.WriteLine("ref and out are not interchangeable, and ref/out cannot be overloaded only by those keywords.");
            Console.WriteLine("Prefer returning a tuple or a result object when multiple outputs improve readability.");
            Console.WriteLine("Avoid ref parameters when a normal return value communicates the result clearly.");
            Console.WriteLine("Never expose mutable state by ref without a deliberate API design reason.");
            Console.WriteLine();
        }

        private static void AddTen(ref int value)
        {
            value += 10;
        }

        private static void Swap(ref int first, ref int second)
        {
            Console.WriteLine(first);
            Console.WriteLine(second);
            (first, second) = (second, first);
            Console.WriteLine(first);
            Console.WriteLine(second);
        }

        private static bool TryDivide(int dividend, int divisor, out int quotient, out int remainder)
        {
            if (divisor == 0)
            {
                quotient = 0;
                remainder = 0;
                return false;
            }

            quotient = dividend / divisor;
            remainder = dividend % divisor;
            return true;
        }

        private static void PrintMeasurement(in LargeMeasurement measurement)
        {
            Console.WriteLine($"Measurement: {measurement.Width} x {measurement.Height} x {measurement.Depth}");
        }

        private static void RenamePerson(Person person, string newName)
        {
            person.Name = newName;
        }

        private static void ReplacePerson(ref Person person, string newName)
        {
            person = new Person(newName);
        }

        private static ref int FindHighest(int[] values)
        {
            int highestIndex = 0;

            for (int index = 1; index < values.Length; index++)
            {
                if (values[index] > values[highestIndex])
                {
                    highestIndex = index;
                }
            }

            return ref values[highestIndex];
        }

        private static ref readonly int FindHighestReadOnly(int[] values)
        {
            return ref FindHighest(values);
        }

        private readonly record struct LargeMeasurement(double Width, double Height, double Depth);

        private sealed class Person(string name)
        {
            public string Name { get; set; } = name;
        }
    }
}
