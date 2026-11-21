namespace DotNetLibrary._01Fundamental
{
    public class DataTypes
    {
        public static void RunExamples()
        {
            Console.WriteLine("Data types in C#");
            Console.WriteLine(new string('=', 40));

            ExplainTypeCategories();
            ShowIntegralTypes();
            ShowFloatingPointAndDecimalTypes();
            ShowOtherBuiltInValueTypes();
            ShowReferenceTypes();
            ShowNullableTypes();
            ShowArraysAndTuples();
            ShowEnumsAndCustomTypes();
            ShowVarObjectAndDynamic();
            ShowConversions();
            Console.WriteLine();
        }

        private static void ExplainTypeCategories()
        {
            Console.WriteLine("--- Type categories ---");
            Console.WriteLine("Value types store their data directly. Examples: numbers, bool, char, structs, and enums.");
            Console.WriteLine("Reference types store a reference to an object. Examples: string, arrays, classes, and interfaces.");
            Console.WriteLine("A value type normally has a value; a reference can also be null.");
            Console.WriteLine("Every C# type ultimately derives from System.Object.");
            Console.WriteLine();
        }

        private static void ShowIntegralTypes()
        {
            Console.WriteLine("--- Integral numeric types ---");

            // Signed types support negative and positive whole numbers.
            sbyte signedByte = -128;       // -128 to 127; 8-bit
            short shortNumber = -32_000;   // -32,768 to 32,767; 16-bit
            int integer = 2_000_000_000;   // approximately -2.1 to 2.1 billion; 32-bit
            long longNumber = 9_000_000_000L; // 64-bit; L marks a long literal

            // Unsigned types store only zero and positive whole numbers.
            byte byteNumber = 255;         // 0 to 255; 8-bit
            ushort unsignedShort = 65_000; // 0 to 65,535; 16-bit
            uint unsignedInteger = 4_000_000_000U; // U marks a uint literal
            ulong unsignedLong = 18_000_000_000UL; // UL marks a ulong literal

            Console.WriteLine($"sbyte: {signedByte}, byte: {byteNumber}");
            Console.WriteLine($"short: {shortNumber}, ushort: {unsignedShort}");
            Console.WriteLine($"int: {integer}, uint: {unsignedInteger}");
            Console.WriteLine($"long: {longNumber}, ulong: {unsignedLong}");
            Console.WriteLine("int is the usual choice for whole-number calculations.");
            Console.WriteLine();
        }

        private static void ShowFloatingPointAndDecimalTypes()
        {
            Console.WriteLine("--- Floating-point and decimal types ---");

            // float has less precision and uses the F suffix. double is the
            // default type for decimal literals and is a common general-purpose type.
            float temperature = 36.5F;
            double scientificNumber = 6.022e23;

            // decimal has high base-10 precision and is commonly used for money.
            decimal accountBalance = 1_250.75M;

            Console.WriteLine($"float: {temperature} ({sizeof(float)} bytes)");
            Console.WriteLine($"double: {scientificNumber:E2} ({sizeof(double)} bytes)");
            Console.WriteLine($"decimal: {accountBalance:C} ({sizeof(decimal)} bytes)");
            Console.WriteLine("Use decimal for financial calculations; use double for most scientific calculations.");
            Console.WriteLine();
        }

        private static void ShowOtherBuiltInValueTypes()
        {
            Console.WriteLine("--- Other built-in value types ---");

            bool isAvailable = true;
            char grade = 'A';
            DateTime currentDate = DateTime.UtcNow;
            DateTimeOffset currentDateWithOffset = DateTimeOffset.Now;
            Guid identifier = Guid.NewGuid();
            nint nativeInteger = 64;
            nuint nativeUnsignedInteger = 128;

            Console.WriteLine($"bool: {isAvailable}");
            Console.WriteLine($"char: {grade}");
            Console.WriteLine($"DateTime UTC: {currentDate:O}");
            Console.WriteLine($"DateTimeOffset: {currentDateWithOffset:O}");
            Console.WriteLine($"Guid: {identifier}");
            Console.WriteLine($"nint: {nativeInteger}, nuint: {nativeUnsignedInteger}");
            Console.WriteLine("DateTime, DateTimeOffset, and Guid are structs, so they are value types.");
            Console.WriteLine();
        }

        private static void ShowReferenceTypes()
        {
            Console.WriteLine("--- Reference types ---");

            string text = "C# string";
            int[] numbers = { 10, 20, 30 };
            Person person = new("Ada", "Lovelace");
            IDescribable describable = person;

            Console.WriteLine($"string: {text}");
            Console.WriteLine($"array: {string.Join(", ", numbers)}");
            Console.WriteLine($"class: {person.FullName}");
            Console.WriteLine($"interface: {describable.Describe()}");

            // Both variables refer to the same array object. Changing it through
            // one reference is visible through the other reference.
            int[] sameArray = numbers;
            sameArray[0] = 99;
            Console.WriteLine($"Shared array after change: {numbers[0]}");

            // string is a reference type, but strings are immutable. Operations
            // create a new string instead of changing the original string object.
            string originalText = "Hello";
            string changedText = originalText + " C#";
            Console.WriteLine($"Immutable string: '{originalText}' -> '{changedText}'");
            Console.WriteLine();
        }

        private static void ShowNullableTypes()
        {
            Console.WriteLine("--- Nullable types ---");

            // The ? suffix allows a value type to represent the absence of a value.
            int? optionalAge = null;
            optionalAge = 30;

            string? optionalName = null;
            Console.WriteLine($"Nullable int: {optionalAge}");
            Console.WriteLine($"Nullable string: {optionalName ?? "No name"}");
            Console.WriteLine($"Has value: {optionalAge.HasValue}");
            Console.WriteLine($"Value or default: {optionalAge.GetValueOrDefault()}");

            // Nullable reference annotations document that a reference may be null;
            // they enable compiler warnings but do not create a new runtime type.
            Console.WriteLine("Nullable reference types are checked by the compiler.");
            Console.WriteLine();
        }

        private static void ShowArraysAndTuples()
        {
            Console.WriteLine("--- Arrays and tuples ---");

            int[] oneDimensional = { 1, 2, 3 };
            int[,] twoDimensional = { { 1, 2 }, { 3, 4 } };
            int[][] jagged = { new[] { 1, 2 }, new[] { 3, 4, 5 } };
            (string Name, int Age) tuple = ("Grace", 28);

            Console.WriteLine($"One-dimensional array length: {oneDimensional.Length}");
            Console.WriteLine($"Two-dimensional array [1, 1]: {twoDimensional[1, 1]}");
            Console.WriteLine($"Jagged array second row length: {jagged[1].Length}");
            Console.WriteLine($"Named tuple: {tuple.Name}, {tuple.Age}");
            Console.WriteLine("Arrays are reference types; tuple values are value types.");
            Console.WriteLine();
        }

        private static void ShowEnumsAndCustomTypes()
        {
            Console.WriteLine("--- Enums, structs, classes, and interfaces ---");

            OrderStatus status = OrderStatus.Shipped;
            Dimensions dimensions = new(10.5, 5.25);
            Person person = new("Katherine", "Johnson");

            Console.WriteLine($"Enum: {status} ({(int)status})");
            Console.WriteLine($"Struct: {dimensions.Width} x {dimensions.Height}");
            Console.WriteLine($"Class: {person.FullName}");
            Console.WriteLine($"Interface behavior: {person.Describe()}");
            Console.WriteLine("Enums and structs are value types; classes and interfaces are reference-based types.");
            Console.WriteLine();
        }

        private static void ShowVarObjectAndDynamic()
        {
            Console.WriteLine("--- var, object, and dynamic ---");

            // var is compile-time type inference. The variable remains strongly typed.
            var inferredNumber = 42;       // inferred as int
            var inferredText = "inferred"; // inferred as string

            // object can hold any value, but value types are boxed when assigned to it.
            object boxedValue = 42;
            object referenceValue = "text";

            // dynamic defers member/type checking until runtime. Use it carefully;
            // an invalid operation causes a RuntimeBinderException at runtime.
            dynamic dynamicValue = 42;
            dynamicValue = "now a string";

            Console.WriteLine($"var types: {inferredNumber.GetType().Name}, {inferredText.GetType().Name}");
            Console.WriteLine($"object values: {boxedValue}, {referenceValue}");
            Console.WriteLine($"dynamic value: {dynamicValue}");
            Console.WriteLine();
        }

        private static void ShowConversions()
        {
            Console.WriteLine("--- Type conversions ---");

            int integer = 100;
            long implicitConversion = integer; // Widening conversion: safe and implicit.
            int explicitConversion = (int)implicitConversion; // Explicit cast.
            double parsedNumber = double.Parse("12.5");
            bool validNumber = int.TryParse("123", out int parsedInteger);

            Console.WriteLine($"Implicit int to long: {implicitConversion}");
            Console.WriteLine($"Explicit long to int: {explicitConversion}");
            Console.WriteLine($"Parse: {parsedNumber}");
            Console.WriteLine($"TryParse succeeded: {validNumber}, value: {parsedInteger}");
            Console.WriteLine("Prefer TryParse for user input because it avoids exceptions for invalid text.");
            Console.WriteLine();
        }

        private enum OrderStatus
        {
            Pending,
            Processing,
            Shipped,
            Delivered
        }

        private readonly struct Dimensions(double width, double height)
        {
            public double Width { get; } = width;
            public double Height { get; } = height;
        }

        private sealed class Person(string firstName, string lastName) : IDescribable
        {
            public string FullName { get; } = $"{firstName} {lastName}";

            public string Describe() => $"Person: {FullName}";
        }

        private interface IDescribable
        {
            string Describe();
        }
    }
}
