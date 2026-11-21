namespace DotNetLibrary._01Fundamental
{
    public class NullableTypes
    {
        public static void RunExamples()
        {
            Console.WriteLine("Nullable types in C#");
            Console.WriteLine(new string('=', 40));

            ExplainNullableCategories();
            ShowNullableValueTypes();
            ShowNullOperators();
            ShowPatternMatching();
            ShowNullableReferenceTypes();
            ShowCollectionsAndApis();
            ShowNullableGenericMethods();
            ShowBoxingBehavior();
            ExplainCommonMistakes();
            Console.WriteLine();
        }

        private static void ExplainNullableCategories()
        {
            Console.WriteLine("--- Nullable categories ---");
            Console.WriteLine("Nullable value type: T? or Nullable<T>; it represents a value or no value.");
            Console.WriteLine("Nullable reference type: T?; it documents that a reference may be null.");
            Console.WriteLine("A nullable value type changes the runtime representation; nullable reference annotations do not.");
            Console.WriteLine("Null means absence of a value or reference, not zero, false, or an empty string.");
            Console.WriteLine();
        }

        private static void ShowNullableValueTypes()
        {
            Console.WriteLine("--- Nullable value types ---");

            int? scoreWithValue = 95;
            int? scoreWithoutValue = null;
            Nullable<int> sameType = 100;
            DateTime? lastLogin = null;

            Console.WriteLine($"Value: {scoreWithValue}");
            Console.WriteLine($"Has value: {scoreWithValue.HasValue}");
            Console.WriteLine($"No value: {scoreWithoutValue.HasValue}");
            Console.WriteLine($"Nullable<T> syntax: {sameType}");
            Console.WriteLine($"Nullable DateTime: {lastLogin?.ToString("O") ?? "Never"}");

            // Value is safe only after HasValue has been checked. Accessing Value
            // while it is null throws InvalidOperationException.
            if (scoreWithValue.HasValue)
            {
                Console.WriteLine($"Value property: {scoreWithValue.Value}");
            }

            Console.WriteLine($"Default when null: {scoreWithoutValue.GetValueOrDefault()}");
            Console.WriteLine($"Custom default: {scoreWithoutValue.GetValueOrDefault(-1)}");
            Console.WriteLine();
        }

        private static void ShowNullOperators()
        {
            Console.WriteLine("--- Null operators ---");

            string? missingName = null;
            string displayName = missingName ?? "Unknown";
            Console.WriteLine($"?? fallback: {displayName}");

            string? nameToInitialize = null;
            nameToInitialize ??= "Assigned only when null";
            nameToInitialize ??= "This value is ignored";
            Console.WriteLine($"??= assignment: {nameToInitialize}");

            Person? missingPerson = null;
            Person existingPerson = new("Ada");

            // ?. stops evaluation when the receiver is null and returns null.
            Console.WriteLine($"Null conditional: {missingPerson?.Name ?? "No person"}");
            Console.WriteLine($"Null conditional with value: {existingPerson?.Name}");

            int? nameLength = missingName?.Length;
            Console.WriteLine($"Nullable result from ?.: {nameLength?.ToString() ?? "No length"}");

            int[]? missingNumbers = null;
            Console.WriteLine($"Null conditional index: {missingNumbers?[0].ToString() ?? "No item"}");
            Console.WriteLine();
        }

        private static void ShowPatternMatching()
        {
            Console.WriteLine("--- Null checks and pattern matching ---");

            string? input = GetOptionalInput();

            if (input is not null)
            {
                // The compiler knows input is non-null inside this branch.
                Console.WriteLine($"Non-null input: {input.ToUpperInvariant()}");
            }
            else
            {
                Console.WriteLine("Input is null.");
            }

            if (input is { Length: > 0 } nonEmptyInput)
            {
                Console.WriteLine($"Non-empty input: {nonEmptyInput}");
            }

            int? optionalNumber = 10;
            if (optionalNumber is int number)
            {
                Console.WriteLine($"Pattern extracted number: {number}");
            }

            Console.WriteLine();
        }

        private static void ShowNullableReferenceTypes()
        {
            Console.WriteLine("--- Nullable reference types ---");

            // Nullable reference type analysis is enabled by <Nullable>enable</Nullable>
            // in the project file. It gives warnings during compilation, not runtime
            // protection. A reference can still be null at runtime.
            string requiredText = "This should not be null";
            string? optionalText = null;
            Person person = new("Grace");
            Person? optionalPerson = null;

            Console.WriteLine(requiredText);
            Console.WriteLine(optionalText ?? "Optional text was absent");
            Console.WriteLine(person.Name);
            Console.WriteLine(optionalPerson?.Name ?? "Optional person was absent");

            // The null-forgiving operator suppresses a compiler warning. It does
            // not perform a check and should only be used when null was proven by
            // some external invariant. This line is intentionally not executed:
            // string definitelyNotNull = optionalText!;
            Console.WriteLine("The ! operator suppresses analysis; it does not prevent NullReferenceException.");
            Console.WriteLine();
        }

        private static void ShowCollectionsAndApis()
        {
            Console.WriteLine("--- Nullable values in collections and APIs ---");

            var nullableScores = new List<int?> { 10, null, 30 };
            int total = nullableScores.Where(score => score.HasValue)
                                      .Sum(score => score!.Value);

            var names = new Dictionary<int, string?>
            {
                [1] = "First",
                [2] = null
            };

            Console.WriteLine($"Non-null score total: {total}");
            Console.WriteLine($"Dictionary value: {names[2] ?? "Missing"}");

            if (TryGetUserName(1, out string? userName))
            {
                Console.WriteLine($"API returned: {userName}");
            }

            if (!TryGetUserName(99, out string? missingUserName))
            {
                Console.WriteLine($"Missing API value: {missingUserName ?? "null"}");
            }

            Console.WriteLine("Use nullable return values when absence is expected and meaningful.");
            Console.WriteLine();
        }

        private static void ShowNullableGenericMethods()
        {
            Console.WriteLine("--- Generic nullable methods ---");

            Console.WriteLine($"Struct value: {DescribeStruct<int>(42)}");
            Console.WriteLine($"Missing struct value: {DescribeStruct<int>(null)}");
            Console.WriteLine($"Reference value: {DescribeReference("C#")}");
            Console.WriteLine($"Missing reference value: {DescribeReference<string?>(null)}");
            Console.WriteLine();
        }

        private static void ShowBoxingBehavior()
        {
            Console.WriteLine("--- Nullable boxing behavior ---");

            int? value = 42;
            int? noValue = null;
            object boxedValue = value;
            object? boxedNull = noValue;

            // A nullable value containing a value boxes as its underlying type.
            // A null nullable value boxes to a null reference.
            Console.WriteLine($"Value box runtime type: {boxedValue.GetType().Name}");
            Console.WriteLine($"Null nullable boxes to null: {boxedNull is null}");
            Console.WriteLine();
        }

        private static void ExplainCommonMistakes()
        {
            Console.WriteLine("--- Common mistakes ---");
            Console.WriteLine("Do not use Nullable<T>.Value without checking HasValue.");
            Console.WriteLine("Do not confuse null with 0, false, or an empty string.");
            Console.WriteLine("Do not use ! as a substitute for a real null check.");
            Console.WriteLine("Use ?? for defaults and ?. for safe member access.");
            Console.WriteLine("Use TryParse/TryGet patterns when failure or absence is expected.");
            Console.WriteLine("Treat external input, database columns, JSON, and API responses as potentially null.");
            Console.WriteLine();
        }

        private static string? GetOptionalInput() => null;

        private static bool TryGetUserName(int id, out string? name)
        {
            name = id == 1 ? "User one" : null;
            return name is not null;
        }

        private static string DescribeStruct<T>(T? value) where T : struct
        {
            return value.HasValue ? $"{value.Value}" : "No value";
        }

        private static string DescribeReference<T>(T? value) where T : class
        {
            return value is not null ? value.ToString() : "No reference";
        }

        private sealed class Person(string name)
        {
            public string Name { get; } = name;
        }
    }
}
