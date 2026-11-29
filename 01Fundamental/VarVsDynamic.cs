namespace DotNetLibrary._01Fundamental
{
    public class VarVsDynamic
    {
        // var and dynamic are not interchangeable. var preserves static typing
        // by asking the compiler to infer a type; dynamic postpones member and
        // operation binding until runtime.
        public static void RunExamples()
        {
            ExplainTheCoreDifference();
            ShowVarInferenceRules();
            ShowVarUseCases();
            ShowDynamicRuntimeBinding();
            ShowDynamicFailures();
            ShowOverloadAndGenericBehavior();
            ShowDynamicConversionsAndNulls();
            ExplainPerformanceAndBestPractices();
        }

        private static void ExplainTheCoreDifference()
        {
            Console.WriteLine("--- var versus dynamic ---");

            var staticallyTyped = 10;
            dynamic dynamicallyTyped = 10;

            // staticallyTyped = "text"; // Compile-time error: inferred as int.
            dynamicallyTyped = "text";    // Valid: the value's runtime type changed.

            Console.WriteLine($"var has compile-time type: {staticallyTyped.GetType().Name}");
            Console.WriteLine($"dynamic currently has runtime type: {dynamicallyTyped.GetType().Name}");
            Console.WriteLine("var is a compile-time convenience, not a dynamic type.");
            Console.WriteLine("dynamic is effectively an instruction to defer binding to the runtime binder.");
            Console.WriteLine();
        }

        private static void ShowVarInferenceRules()
        {
            Console.WriteLine("--- var inference rules ---");

            var integer = 10;              // int
            var largeInteger = 10L;        // long
            var amount = 12.50m;            // decimal
            var text = "C#";               // string
            var nullableNumber = (int?)null; // int?
            var list = new List<string>(); // List<string>

            Console.WriteLine($"{integer.GetType().Name}, {largeInteger.GetType().Name}, {amount.GetType().Name}");
            Console.WriteLine($"{text.GetType().Name}, {nullableNumber?.GetType().Name ?? "null"}, {list.GetType().Name}");

            // var must have an initializer because the compiler needs a type.
            // var missingInitializer;                  // Does not compile.
           //  var nullOnly = null;                     // Cannot infer a type.
            // var parameter (int value) => value * 2;  // Cannot be a parameter type.
            // var field;                               // Cannot be a field type.

            Console.WriteLine("var requires an initializer and cannot be used for fields, parameters, or return types.");
            Console.WriteLine("The inferred type is fixed at compile time and cannot be changed later.");
            Console.WriteLine("var does not make an application weakly typed and does not affect runtime performance by itself.");
            Console.WriteLine();
        }

        private static void ShowVarUseCases()
        {
            Console.WriteLine("--- Good uses of var ---");

            var customer = new Customer("Asha");
            var customers = new List<Customer> { customer };
            var query = customers.Where(item => item.Name.StartsWith('A'));

            Console.WriteLine($"Object type: {customer.GetType().Name}");
            Console.WriteLine($"Query result count: {query.Count()}");

            var anonymous = new { Id = 1, Description = "Temporary projection" };
            Console.WriteLine($"Anonymous type: {anonymous.Description}");
            Console.WriteLine("var is useful when the right-hand side makes the type obvious.");
            Console.WriteLine("It is especially useful for generic types, LINQ results, and anonymous types.");
            Console.WriteLine("Do not use var when the type communicates an important domain decision that is not obvious.");
            Console.WriteLine();
        }

        private static void ShowDynamicRuntimeBinding()
        {
            Console.WriteLine("--- dynamic runtime binding ---");

            dynamic value = 10;
            Console.WriteLine($"Dynamic addition: {value + 5}");

            value = "Hello";
            Console.WriteLine($"Dynamic string operation: {value.ToUpperInvariant()}");

            dynamic customer = new Customer("Mina");
            Console.WriteLine($"Dynamic member access: {customer.Name}");

            dynamic numbers = new List<int> { 1, 2, 3 };
            Console.WriteLine($"Dynamic method invocation: {numbers.Count}");

            Console.WriteLine("The compiler emits dynamic call-site metadata; the runtime resolves the operation using the current value.");
            Console.WriteLine("After an operation is bound, the runtime can cache that call site for compatible runtime types.");
            Console.WriteLine();
        }

        private static void ShowDynamicFailures()
        {
            Console.WriteLine("--- dynamic failures happen at runtime ---");

            dynamic value = "text";
            try
            {
                // This compiles, but string has no Multiply method.
                Console.WriteLine(value.Multiply(2));
            }
            catch (Microsoft.CSharp.RuntimeBinder.RuntimeBinderException exception)
            {
                Console.WriteLine($"Missing member: {exception.GetType().Name}");
            }

            try
            {
                value = 10;
                Console.WriteLine(value.Length);
            }
            catch (Microsoft.CSharp.RuntimeBinder.RuntimeBinderException exception)
            {
                Console.WriteLine($"Invalid operation for runtime type: {exception.GetType().Name}");
            }

            Console.WriteLine("A typo or invalid member access with var is normally caught at compile time; with dynamic it may fail in production.");
            Console.WriteLine();
        }

        private static void ShowOverloadAndGenericBehavior()
        {
            Console.WriteLine("--- overloads and generic methods ---");

            object staticallyObject = "static dispatch";
            dynamic dynamicallyObject = "dynamic dispatch";

            Describe(staticallyObject);   // Chooses Describe(object) at compile time.
            Describe(dynamicallyObject);   // Chooses Describe(string) at runtime.

            dynamic number = 42;
            PrintType(number);             // Generic type argument is selected at runtime.
            PrintType((object)number);     // Generic type argument is object at compile time.

            Console.WriteLine("dynamic can change overload and generic method selection because the runtime type participates in binding.");
            Console.WriteLine();
        }

        private static void ShowDynamicConversionsAndNulls()
        {
            Console.WriteLine("--- conversions, null, and dynamic ---");

            dynamic textNumber = "42";
            int converted = int.Parse((string)textNumber);
            Console.WriteLine($"Explicit conversion from dynamic: {converted}");

            dynamic nullableValue = null;
            Console.WriteLine($"Dynamic null comparison: {nullableValue is null}");

            try
            {
                // Accessing a member on a dynamic null fails at runtime.
                Console.WriteLine(nullableValue.Length);
            }
            catch (Microsoft.CSharp.RuntimeBinder.RuntimeBinderException exception)
            {
                Console.WriteLine($"Null member access: {exception.GetType().Name}");
            }

            Console.WriteLine("A dynamic result may need an explicit cast when assigning to a statically typed variable.");
            Console.WriteLine("Prefer pattern matching or normal casts when the expected type is known.");
            Console.WriteLine();
        }

        private static void ExplainPerformanceAndBestPractices()
        {
            Console.WriteLine("--- performance and best practices ---");
            Console.WriteLine("var has the same generated type and performance as writing that type explicitly.");
            Console.WriteLine("dynamic adds runtime binding, can hide errors, and may add call-site overhead.");
            Console.WriteLine("dynamic values can also cause conversions or boxing when interacting with value types.");
            Console.WriteLine("Use dynamic only for COM automation, scripting, reflection-like boundaries, or genuinely dynamic data.");
            Console.WriteLine("For JSON or unknown schemas, prefer a typed DTO, JsonDocument, or JsonElement when practical.");
            Console.WriteLine("Use object when you need a common static base type; use var when the compile-time type is known.");
            Console.WriteLine();
        }

        private static void Describe(object value) => Console.WriteLine($"object overload: {value}");

        private static void Describe(string value) => Console.WriteLine($"string overload: {value}");

        private static void PrintType<T>(T value) => Console.WriteLine($"Generic type: {typeof(T).Name}, value: {value}");

        private sealed class Customer(string name)
        {
            public string Name { get; } = name;
        }
    }
}
