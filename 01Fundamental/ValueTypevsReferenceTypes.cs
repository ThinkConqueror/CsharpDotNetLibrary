namespace DotNetLibrary._01Fundamental
{
    public class ValueTypevsReferenceTypes
    {
        // A value type variable contains its data. A reference type variable
        // contains a reference to an object whose data is stored elsewhere.
        // This method is intentionally executable so each interview rule can
        // be observed rather than learned only as a definition.
        public static void RunExamples()
        {
            ExplainTheCoreDifference();
            ShowCopySemantics();
            ShowMutationThroughReferences();
            ExplainParameterPassing();
            ShowStructAndClassDesign();
            ShowBoxingAndNullableValues();
            ExplainEqualityAndMemory();
            ExplainInterviewRules();
        }

        private static void ExplainTheCoreDifference()
        {
            Console.WriteLine("--- Value types and reference types ---");
            Console.WriteLine("Value type: the variable directly contains a value.");
            Console.WriteLine("Reference type: the variable contains a reference to an object.");
            Console.WriteLine("Value types include struct, enum, and the built-in numeric, bool, and char types.");
            Console.WriteLine("Reference types include class, interface, delegate, array, string, and object.");
            Console.WriteLine("Every type ultimately derives from object, but that does not make every type a reference type.");
            Console.WriteLine();
        }

        private static void ShowCopySemantics()
        {
            Console.WriteLine("--- Assignment copies ---");

            int firstNumber = 10;
            int secondNumber = firstNumber;
            secondNumber = 20;

            Console.WriteLine($"Value copy: first={firstNumber}, second={secondNumber}");

            Person firstPerson = new("Asha", 30);
            Person secondPerson = firstPerson;
            secondPerson.Age = 31;

            Console.WriteLine($"Reference copy: first age={firstPerson.Age}, second age={secondPerson.Age}");
            Console.WriteLine($"Both variables refer to the same object: {ReferenceEquals(firstPerson, secondPerson)}");
            Console.WriteLine();
        }

        private static void ShowMutationThroughReferences()
        {
            Console.WriteLine("--- Mutation and replacement ---");

            Person person = new("Ben", 25);
            Person anotherReference = person;
            anotherReference.Name = "Changed through the other reference";
            Console.WriteLine($"Mutating the object is visible through both references: {person.Name}");

            anotherReference = new Person("New object", 40);
            Console.WriteLine($"Replacing one reference does not replace the first reference: {person.Name}");
            Console.WriteLine($"New reference points to: {anotherReference.Name}");

            NumberHolder holder = new(10);
            ChangeValueType(holder.Value);
            Console.WriteLine($"A value-type parameter is copied: {holder.Value}");
            ChangeObject(holder);
            Console.WriteLine($"An object parameter can mutate the referenced object: {holder.Value}");
            Console.WriteLine();
        }

        private static void ExplainParameterPassing()
        {
            Console.WriteLine("--- Parameter passing: by value is the default ---");

            int number = 10;
            ChangeValueType(number);
            Console.WriteLine($"Passing int by value leaves the caller unchanged: {number}");

            Person person = new("Cleo", 20);
            ChangeObject(person);
            Console.WriteLine($"Passing a class by value still allows object mutation: {person.Age}");

            ReplaceObject(person);
            Console.WriteLine($"Reassigning a by-value reference parameter does not replace the caller variable: {person.Name}");

            ReplaceObject(ref person);
            Console.WriteLine($"ref passes the variable itself, so replacement is visible: {person.Name}");
            Console.WriteLine("Important interview distinction: a reference type is not automatically passed by reference.");
            Console.WriteLine();
        }

        private static void ShowStructAndClassDesign()
        {
            Console.WriteLine("--- Struct and class design ---");

            Point valuePoint = new(1, 2);
            Point copiedPoint = valuePoint;
            copiedPoint.X = 99;
            Console.WriteLine($"Struct copy: original={valuePoint}, copy={copiedPoint}");

            MutablePoint referencePoint = new(1, 2);
            MutablePoint sameReference = referencePoint;
            sameReference.X = 99;
            Console.WriteLine($"Class reference: original={referencePoint}, other={sameReference}");

            Console.WriteLine("Prefer a struct for small, data-centric values with value equality and short lifetimes.");
            Console.WriteLine("Prefer a class for identity, inheritance, shared mutable state, or larger/long-lived objects.");
            Console.WriteLine("A struct is not guaranteed to be on the stack; placement is a runtime/JIT detail.");
            Console.WriteLine();
        }

        private static void ShowBoxingAndNullableValues()
        {
            Console.WriteLine("--- Boxing and nullable value types ---");

            int number = 42;
            object boxedNumber = number;
            number = 100;
            int unboxedNumber = (int)boxedNumber;
            Console.WriteLine($"Boxing copies 42 into an object: original={number}, boxed={unboxedNumber}");
            Console.WriteLine("Boxing allocates an object and can add GC and type-conversion overhead.");

            int? present = 7;
            int? absent = null;
            object boxedPresent = present;
            object? boxedAbsent = absent;
            Console.WriteLine($"A non-null nullable boxes as its underlying type: {boxedPresent.GetType().Name}");
            Console.WriteLine($"A null nullable boxes to null: {boxedAbsent is null}");
            Console.WriteLine("Generic collections such as List<int> avoid boxing that an ArrayList would require.");
            Console.WriteLine();
        }

        private static void ExplainEqualityAndMemory()
        {
            Console.WriteLine("--- Equality and memory model ---");

            Point firstPoint = new(1, 2);
            Point secondPoint = new(1, 2);
            Console.WriteLine($"Struct equality is commonly value-based: {firstPoint.Equals(secondPoint)}");

            Person firstPerson = new("Dana", 28);
            Person secondPerson = new("Dana", 28);
            Console.WriteLine($"Class default equality is commonly identity-based: {firstPerson.Equals(secondPerson)}");

            Console.WriteLine("The stack/heap distinction is an implementation detail, not the definition of value/reference type.");
            Console.WriteLine("A class object can contain value-type fields, and a struct can be stored inside an object or array.");
            Console.WriteLine();
        }

        private static void ExplainInterviewRules()
        {
            Console.WriteLine("--- Interview rules to remember ---");
            Console.WriteLine("1. Assignment copies a value; assignment of a reference copies the reference.");
            Console.WriteLine("2. Passing parameters by value is the default for both value and reference types.");
            Console.WriteLine("3. A by-value class parameter copies the reference, not the object; mutation is therefore visible.");
            Console.WriteLine("4. ref, out, and in control whether the variable itself is passed or accessed by reference.");
            Console.WriteLine("5. Boxing converts a value type to object/interface and creates an object representation.");
            Console.WriteLine("6. readonly struct and record struct can protect value semantics; immutability is a design choice.");
            Console.WriteLine("7. Nullable<T> adds a null state to a value type; nullable reference types are compiler annotations.");
            Console.WriteLine();
        }

        private static void ChangeValueType(int value) => value = 999;

        private static void ChangeObject(NumberHolder holder) => holder.Value = 999;

        private static void ChangeObject(Person person) => person.Age = 99;

        private static void ReplaceObject(Person person) => person = new Person("Replacement", 1);

        private static void ReplaceObject(ref Person person) => person = new Person("Replacement through ref", 1);

        private sealed class Person(string name, int age)
        {
            public string Name { get; set; } = name;
            public int Age { get; set; } = age;
        }

        private sealed class NumberHolder(int value)
        {
            public int Value { get; set; } = value;
        }

        private struct Point(int x, int y)
        {
            public int X { get; set; } = x;
            public int Y { get; set; } = y;

            public override string ToString() => $"({X}, {Y})";
        }

        private sealed class MutablePoint(int x, int y)
        {
            public int X { get; set; } = x;
            public int Y { get; set; } = y;

            public override string ToString() => $"({X}, {Y})";
        }
    }
}
