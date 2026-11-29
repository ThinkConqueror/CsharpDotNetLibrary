using System.Globalization;

namespace DotNetLibrary._01Fundamental
{
    public class TypeCasting
    {
        public static void RunExamples()
        {
            Console.WriteLine("Type casting and type conversion in C#");
            Console.WriteLine(new string('=', 40));

            ExplainCastingCategories();
            ShowImplicitNumericConversions();
            ShowExplicitNumericConversions();
            ShowCheckedOverflow();
            ShowNullableConversions();
            ShowReferenceConversions();
            ShowBoxingAndUnboxing();
            ShowStringConversions();
            ShowEnumConversions();
            ShowUserDefinedConversions();
            ShowDynamicAndPatternMatching();
            ExplainBestPractices();
            Console.WriteLine();
        }

        private static void ExplainCastingCategories()
        {
            Console.WriteLine("--- Casting categories ---");
            Console.WriteLine("Implicit conversion: the compiler knows the conversion is safe and inserts it automatically.");
            Console.WriteLine("Explicit conversion: the cast operator tells the compiler that you accept possible data loss or failure.");
            Console.WriteLine("Reference conversion: changes the view of an object without changing the object itself.");
            Console.WriteLine("Boxing: copies a value type into an object on the managed heap.");
            Console.WriteLine("Parsing: converts text into a value by interpreting its characters.");
            Console.WriteLine("Conversion is broader than casting; Convert, Parse, and user-defined operators are also conversions.");
            Console.WriteLine();
        }

        private static void ShowImplicitNumericConversions()
        {
            Console.WriteLine("--- Implicit numeric conversions ---");

            int integer = 100;
            long longNumber = integer;
            double doubleNumber = longNumber;
            decimal decimalNumber = integer;

            // These widening conversions preserve the value for the supported
            // numeric ranges and do not require a cast at the call site.
            Console.WriteLine($"int -> long: {longNumber}");
            Console.WriteLine($"long -> double: {doubleNumber}");
            Console.WriteLine($"int -> decimal: {decimalNumber}");

            // A smaller type can also receive a constant if the compiler can prove
            // that the constant is in range.
            const int constantValue =  byte.MaxValue;
            byte constantByte = constantValue;
            Console.WriteLine($"Constant int -> byte: {constantByte}");
            Console.WriteLine();
        }

        private static void ShowExplicitNumericConversions()
        {
            Console.WriteLine("--- Explicit numeric conversions ---");

            double decimalNumber = 12.75;
            int truncatedNumber = (int)decimalNumber;
            decimal preciseMoney = 99.99m;
            int moneyAsInt = (int)preciseMoney;

            // Casting floating-point or decimal values to integral types removes
            // the fractional part; it does not round to the nearest integer.
            Console.WriteLine($"double 12.75 -> int: {truncatedNumber}");
            Console.WriteLine($"decimal 99.99 -> int: {moneyAsInt}");

            long largeNumber = 100;
            int smallerNumber = (int)largeNumber;
            Console.WriteLine($"long -> int: {smallerNumber}");

            // A cast can lose precision or data. It does not validate business
            // rules, so input ranges should be checked when correctness matters.
            Console.WriteLine();
        }

        private static void ShowCheckedOverflow()
        {
            Console.WriteLine("--- checked and unchecked conversions ---");

            int valueOutsideByteRange = 300;
            byte wrappedValue = unchecked((byte)valueOutsideByteRange);
            Console.WriteLine($"Unchecked 300 -> byte: {wrappedValue}");

            try
            {
                byte checkedValue = checked((byte)valueOutsideByteRange);
                Console.WriteLine(checkedValue);
            }
            catch (OverflowException exception)
            {
                Console.WriteLine($"Checked conversion failed: {exception.GetType().Name}");
            }

            // Project-wide checked arithmetic can also be enabled in the project
            // settings. Use checked for financial, security, and validation logic.
            Console.WriteLine("unchecked may wrap; checked throws OverflowException when the result is out of range.");
            Console.WriteLine();
        }

        private static void ShowNullableConversions()
        {
            Console.WriteLine("--- Nullable conversions ---");

            int? optionalNumber = 25;
            long? optionalLong = optionalNumber;
            int? missingNumber = null;
            long? stillMissing = missingNumber;

            Console.WriteLine($"Nullable int -> nullable long: {optionalLong}");
            Console.WriteLine($"Null propagates: {stillMissing?.ToString() ?? "null"}");

            int normalNumber = optionalNumber ?? -1;
            Console.WriteLine($"Nullable value with fallback: {normalNumber}");

            // Explicitly extracting a nullable value requires a value to exist.
            // int invalidNumber = missingNumber.Value; // InvalidOperationException
            if (optionalNumber is int extractedNumber)
            {
                Console.WriteLine($"Pattern-extracted nullable value: {extractedNumber}");
            }

            Console.WriteLine();
        }

        private static void ShowReferenceConversions()
        {
            Console.WriteLine("--- Reference conversions ---");

            Dog dog = new("Rex");
            Animal animal = dog; // Implicit upcast: every Dog is an Animal.
            Dog sameDog = (Dog)animal; // Explicit downcast after knowing the runtime type.

            Console.WriteLine($"Upcast: {animal.Name}");
            Console.WriteLine($"Downcast: {sameDog.Breed}");
            Console.WriteLine($"Same object after cast: {ReferenceEquals(dog, sameDog)}");

            Animal anotherAnimal = new Cat("Milo");
            if (anotherAnimal is Dog anotherDog)
            {
                Console.WriteLine(anotherDog.Breed);
            }
            else
            {
                Console.WriteLine("Pattern matching rejected an incompatible runtime type.");
            }

            // The direct cast below would throw InvalidCastException:
            // Dog invalidDog = (Dog)anotherAnimal;
            Dog? safeDog = anotherAnimal as Dog;
            Console.WriteLine($"as result for incompatible type: {safeDog?.Name ?? "null"}");
            Console.WriteLine();
        }

        private static void ShowBoxingAndUnboxing()
        {
            Console.WriteLine("--- Boxing and unboxing conversions ---");

            int number = 42;
            object boxedNumber = number;
            int unboxedNumber = (int)boxedNumber;

            Console.WriteLine($"Boxed type: {boxedNumber.GetType().Name}");
            Console.WriteLine($"Unboxed value: {unboxedNumber}");

            // Unboxing requires the exact boxed value type. The following would
            // throw InvalidCastException because Int32 is not Int64:
            // long invalidUnbox = (long)boxedNumber;
            Console.WriteLine("Boxing allocates an object; generic collections usually avoid that allocation.");
            Console.WriteLine();
        }

        private static void ShowStringConversions()
        {
            Console.WriteLine("--- String conversion and parsing ---");

            int number = 123;
            string formattedNumber = number.ToString(CultureInfo.InvariantCulture);
            int parsedNumber = int.Parse("456", CultureInfo.InvariantCulture);
            bool parsedSuccessfully = int.TryParse("789", out int tryParsedNumber);
            bool invalidInput = int.TryParse("not numeric", out _);

            Console.WriteLine($"ToString: {formattedNumber}");
            Console.WriteLine($"Parse: {parsedNumber}");
            Console.WriteLine($"TryParse: {parsedSuccessfully}, value={tryParsedNumber}");
            Console.WriteLine($"Invalid TryParse result: {invalidInput}");

            // Parse throws FormatException or OverflowException for bad input.
            // TryParse is usually better for user, file, and API input.
            Console.WriteLine();
        }

        private static void ShowEnumConversions()
        {
            Console.WriteLine("--- Enum conversions ---");

            OrderStatus status = OrderStatus.Shipped;
            int numericStatus = (int)status;
            OrderStatus statusFromNumber = (OrderStatus)2;
            bool defined = Enum.IsDefined(typeof(OrderStatus), numericStatus);
            bool parsed = Enum.TryParse("Delivered", out OrderStatus parsedStatus);

            Console.WriteLine($"Enum -> int: {numericStatus}");
            Console.WriteLine($"int -> enum: {statusFromNumber}");
            Console.WriteLine($"Defined numeric value: {defined}");
            Console.WriteLine($"Parsed enum: {parsed}, value={parsedStatus}");
            Console.WriteLine("Casting an integer to an enum does not prove that the value is defined; validate when needed.");
            Console.WriteLine();
        }

        private static void ShowUserDefinedConversions()
        {
            Console.WriteLine("--- User-defined conversions ---");

            Celsius celsius = new(25);
            Fahrenheit fahrenheit = celsius;
            Celsius convertedBack = (Celsius)fahrenheit;

            Console.WriteLine($"Celsius -> Fahrenheit: {fahrenheit.Value:F1}");
            Console.WriteLine($"Fahrenheit -> Celsius: {convertedBack.Value:F1}");
            Console.WriteLine("User-defined implicit/explicit operators should be predictable and loss-aware.");
            Console.WriteLine();
        }

        private static void ShowDynamicAndPatternMatching()
        {
            Console.WriteLine("--- dynamic and pattern matching ---");

            object value = "text";
            if (value is string text)
            {
                Console.WriteLine($"Pattern matching string: {text.ToUpperInvariant()}");
            }

            dynamic dynamicValue = 10;
            dynamicValue = dynamicValue + 5;
            Console.WriteLine($"dynamic result: {dynamicValue}");
            Console.WriteLine("dynamic defers type checking to runtime and can throw RuntimeBinderException.");
            Console.WriteLine("Prefer pattern matching or static typing when the type is known.");
            Console.WriteLine();
        }

        private static void ExplainBestPractices()
        {
            Console.WriteLine("--- Casting best practices ---");
            Console.WriteLine("Prefer implicit conversions when they preserve meaning and data.");
            Console.WriteLine("Use checked conversions when overflow must be detected.");
            Console.WriteLine("Use TryParse for untrusted text instead of catching normal validation failures.");
            Console.WriteLine("Use is patterns or as when a reference cast may legitimately fail.");
            Console.WriteLine("Do not use casts to hide an incorrect domain model or API contract.");
            Console.WriteLine("Remember that a cast changes the compile-time view; it does not transform an object into another type.");
            Console.WriteLine();
        }

        private enum OrderStatus
        {
            Pending,
            Processing,
            Shipped,
            Delivered
        }

        private class Animal(string name)
        {
            public string Name { get; } = name;
        }

        private sealed class Dog(string name) : Animal(name)
        {
            public string Breed => "Dog";
        }

        private sealed class Cat(string name) : Animal(name)
        {
        }

        private readonly record struct Celsius(double Value)
        {
            public static implicit operator Fahrenheit(Celsius value) =>
                new(value.Value * 9 / 5 + 32);
        }

        private readonly record struct Fahrenheit(double Value)
        {
            public static explicit operator Celsius(Fahrenheit value) =>
                new((value.Value - 32) * 5 / 9);
        }
    }
}
