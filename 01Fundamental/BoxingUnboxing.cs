namespace DotNetLibrary._01Fundamental
{
    public class BoxingUnboxing
    {
        // Call this method from Program.cs to run all examples.
        public static void RunExamples()
        {
            BasicBoxingAndUnboxing();
            BoxingThroughObjectAndInterface();
            StructCopyBehavior();
            NullableValueTypeExample();
            EnumExample();
            CommonExceptions();
            AvoidingBoxingWithGenerics();
        }

        private static void BasicBoxingAndUnboxing()
        {
            Console.WriteLine("--- Basic boxing and unboxing ---");

            // int is a value type. Its value normally lives directly on the stack
            // (or inside another object/array). object is a reference type.
            int number = 42;

            // Boxing copies the value into a new object on the managed heap.
            // The object also stores the value's runtime type (System.Int32).
            object boxedNumber = number;

            // Unboxing extracts the value from the object. The cast must name the
            // exact value type that was boxed.
            int unboxedNumber = (int)boxedNumber;

            Console.WriteLine($"Original value: {number}");
            Console.WriteLine($"Boxed runtime type: {boxedNumber.GetType().Name}");
            Console.WriteLine($"Unboxed value: {unboxedNumber}");
            Console.WriteLine($"Same value: {number == unboxedNumber}");

            // Boxing creates a copy. Changing the original does not change the box.
            number = 100;
            Console.WriteLine($"Original after change: {number}");
            Console.WriteLine($"Box still contains: {boxedNumber}");
            Console.WriteLine();
        }

        private static void BoxingThroughObjectAndInterface()
        {
            Console.WriteLine("--- Boxing through object and interfaces ---");

            double price = 19.99;
            object asObject = price; // Implicit boxing to object.

            IComparable asInterface = price; // Also boxes the double.
            double fromObject = (double)asObject;
            double fromInterface = (double)asInterface;

            Console.WriteLine($"Object value: {fromObject}");
            Console.WriteLine($"Interface value: {fromInterface}");

            // Any value type assigned to object, a non-generic collection, or an
            // interface is boxed. This includes bool, char, decimal, and structs.
            object boxedBoolean = true;
            object boxedCharacter = 'A';
            object boxedDecimal = 12.50m;

            Console.WriteLine($"{boxedBoolean}, {boxedCharacter}, {boxedDecimal}");
            Console.WriteLine();
        }

        private static void StructCopyBehavior()
        {
            Console.WriteLine("--- Structs and boxing ---");

            Point point = new(10, 20);
            object boxedPoint = point;

            // Unboxing returns a copy of the struct. Updating that copy does not
            // update the object that contains the original boxed value.
            Point copiedPoint = (Point)boxedPoint;
            copiedPoint.X = 99;

            Console.WriteLine($"Original point: {point}");
            Console.WriteLine($"Changed unboxed copy: {copiedPoint}");
            Console.WriteLine($"Value still in box: {(Point)boxedPoint}");

            // This does not compile because a property/indexer cannot be changed
            // through an unboxed temporary value:
            // ((Point)boxedPoint).X = 50;
            Console.WriteLine();
        }

        private static void NullableValueTypeExample()
        {
            Console.WriteLine("--- Nullable value types ---");

            int? present = 7;
            int? absent = null;

            // A nullable value type containing a value is boxed as its underlying
            // type (Int32), not as Nullable<Int32>.
            object boxedPresent = present;
            object boxedAbsent = absent;

            Console.WriteLine($"Present value boxed as: {boxedPresent.GetType().Name}");
            Console.WriteLine($"Absent nullable value boxes to null: {boxedAbsent is null}");

            int? unboxedPresent = (int?)boxedPresent;
            int? unboxedAbsent = (int?)boxedAbsent;
            Console.WriteLine($"Unboxed present value: {unboxedPresent}");
            Console.WriteLine($"Unboxed absent value: {unboxedAbsent?.ToString() ?? "null"}");
            Console.WriteLine();
        }

        private static void EnumExample()
        {
            Console.WriteLine("--- Enum boxing ---");

            Day day = Day.Monday;
            object boxedDay = day;

            Day unboxedDay = (Day)boxedDay;
            Console.WriteLine($"Enum value: {unboxedDay}");
            Console.WriteLine($"Underlying numeric value: {(int)unboxedDay}");

            // An enum must be unboxed as the enum type that was boxed. Although
            // Day uses int as its underlying storage, this is not valid:
            // int invalid = (int)boxedDay;
            Console.WriteLine();
        }

        private static void CommonExceptions()
        {
            Console.WriteLine("--- Invalid unboxing examples ---");

            object boxedInt = 10;

            // InvalidCastException: the object contains Int32, not Int64.
            try
            {
                long wrongType = (long)boxedInt;
                Console.WriteLine(wrongType);
            }
            catch (InvalidCastException exception)
            {
                Console.WriteLine($"Wrong value type: {exception.GetType().Name}");
            }

            // NullReferenceException: a direct unboxing cast cannot unbox null.
            object? nullObject = null;
            try
            {
                int wrongNull = (int)nullObject!;
                Console.WriteLine(wrongNull);
            }
            catch (NullReferenceException exception)
            {
                Console.WriteLine($"Null unboxing: {exception.GetType().Name}");
            }

            // Safe alternatives are pattern matching and 'as' for nullable value
            // types. The 'as' operator cannot be used with a non-nullable int.
            if (boxedInt is int safeNumber)
            {
                Console.WriteLine($"Pattern matching safely extracted: {safeNumber}");
            }

            int? safeNullableNumber = nullObject as int?;
            Console.WriteLine($"Safe nullable result: {safeNullableNumber?.ToString() ?? "null"}");
            Console.WriteLine();
        }

        private static void AvoidingBoxingWithGenerics()
        {
            Console.WriteLine("--- Avoiding boxing ---");

            int value = 25;

            // These calls use object and therefore box value when passed in.
            PrintAsObject(value);
            PrintAsObject(value);

            // The generic method receives an int directly. No object is created
            // for the argument when the generic type is known at compile time.
            PrintGeneric(value);
            PrintGeneric(value);

            // Prefer generic collections for value types. ArrayList stores values
            // as object and boxes them; List<int> stores ints without boxing.
            var genericValues = new List<int> { 1, 2, 3 };
            Console.WriteLine($"Generic collection sum: {genericValues.Sum()}");
            Console.WriteLine();
        }

        private static void PrintAsObject(object value)
        {
            Console.WriteLine($"Object parameter: {value}");
        }

        private static void PrintGeneric<T>(T value)
        {
            Console.WriteLine($"Generic parameter ({typeof(T).Name}): {value}");
        }

        private struct Point(int x, int y)
        {
            public int X { get; set; } = x;
            public int Y { get; set; } = y;

            public override string ToString() => $"({X}, {Y})";
        }

        private enum Day
        {
            Sunday,
            Monday,
            Tuesday
        }
    }
}
