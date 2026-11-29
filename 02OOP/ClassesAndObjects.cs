namespace DotNetLibrary._02OOP
{
    public class ClassesAndObjects
    {
        // A class is a reference-type blueprint. An object is a runtime instance
        // created from that blueprint. Run this method to see the concepts in
        // the order they normally appear in real application code.
        public static void RunExamples()
        {
            ExplainClassAndObject();
            ShowConstructorsAndInitialization();
            ShowFieldsPropertiesAndMethods();
            ShowReferenceSemantics();
            ShowEncapsulation();
            ShowStaticMembers();
            ExplainObjectLifetimeAndEquality();
            ExplainInterviewRules();
        }

        private static void ExplainClassAndObject()
        {
            Console.WriteLine("--- Class and object ---");

            Customer customer = new Customer("Asha", "asha@example.com");
            Console.WriteLine($"Object type: {customer.GetType().Name}");
            Console.WriteLine($"Object state: {customer.Name}, {customer.Email}");
            Console.WriteLine($"Object behavior: {customer.GetDisplayName()}");

            Console.WriteLine("A class defines state through fields/properties and behavior through methods.");
            Console.WriteLine("new allocates an object, runs its constructor, and returns a reference to it.");
            Console.WriteLine("A class variable stores a reference; it does not contain the complete object inline.");
            Console.WriteLine();
        }

        private static void ShowConstructorsAndInitialization()
        {
            Console.WriteLine("--- Constructors and initialization ---");

            Customer fromConstructor = new("Ben", "ben@example.com");
            Customer fromObjectInitializer = new("Cleo", "cleo@example.com")
            {
                IsActive = true
            };

            Console.WriteLine($"Constructor object: {fromConstructor.Name}");
            Console.WriteLine($"Object initializer: {fromObjectInitializer.Name}, active={fromObjectInitializer.IsActive}");
            Console.WriteLine("A constructor establishes the minimum valid state of an object.");
            Console.WriteLine("Object initializers assign accessible properties after the constructor runs.");
            Console.WriteLine("If no constructor is declared, C# supplies a parameterless constructor only when possible.");
            Console.WriteLine();
        }

        private static void ShowFieldsPropertiesAndMethods()
        {
            Console.WriteLine("--- Fields, properties, and methods ---");

            BankAccount account = new("ACC-100", 100m);
            account.Deposit(50m);
            account.Withdraw(20m);

            Console.WriteLine($"Read-only identity property: {account.AccountNumber}");
            Console.WriteLine($"Calculated property: {account.BalanceDescription}");
            Console.WriteLine($"Private field exposed through property: {account.Balance:C}");
            Console.WriteLine("Fields store implementation state; properties control access to state.");
            Console.WriteLine("Methods represent operations and can enforce business rules around field changes.");
            Console.WriteLine();
        }

        private static void ShowReferenceSemantics()
        {
            Console.WriteLine("--- Reference semantics ---");

            Customer firstReference = new("Dana", "dana@example.com");
            Customer secondReference = firstReference;
            secondReference.Name = "Changed through second reference";

            Console.WriteLine($"First reference sees mutation: {firstReference.Name}");
            Console.WriteLine($"Same object: {ReferenceEquals(firstReference, secondReference)}");

            secondReference = new Customer("A new object", "new@example.com");
            Console.WriteLine($"Replacing second reference leaves first object: {firstReference.Name}");
            Console.WriteLine($"Second reference now points to: {secondReference.Name}");
            Console.WriteLine("Assignment copies the reference, not the object; both variables can point to one object.");
            Console.WriteLine();
        }

        private static void ShowEncapsulation()
        {
            Console.WriteLine("--- Encapsulation ---");

            Temperature temperature = new(25);
            temperature.Increase(5);
            Console.WriteLine($"Valid temperature: {temperature.Celsius}°C");

            try
            {
                temperature.SetCelsius(-300);
            }
            catch (ArgumentOutOfRangeException exception)
            {
                Console.WriteLine($"Invalid state rejected: {exception.GetType().Name}");
            }

            Console.WriteLine("private hides implementation details from callers.");
            Console.WriteLine("public methods and properties form the class contract.");
            Console.WriteLine("Encapsulation protects invariants; it is more than simply making fields private.");
            Console.WriteLine();
        }

        private static void ShowStaticMembers()
        {
            Console.WriteLine("--- Instance and static members ---");

            Counter first = new();
            Counter second = new();
            first.Increment();
            second.Increment();

            Console.WriteLine($"First instance count: {first.InstanceCount}");
            Console.WriteLine($"Second instance count: {second.InstanceCount}");
            Console.WriteLine($"Shared static count: {Counter.TotalCreated}");
            Console.WriteLine($"Static utility method: {Counter.IsPositive(10)}");
            Console.WriteLine("Instance members require an object and can access instance state.");
            Console.WriteLine("Static members belong to the type and are shared; they cannot directly access instance members.");
            Console.WriteLine();
        }

        private static void ExplainObjectLifetimeAndEquality()
        {
            Console.WriteLine("--- Lifetime, null, and equality ---");

            Customer? missingCustomer = null;
            Console.WriteLine($"A reference can be null: {missingCustomer is null}");

            Customer left = new("Same", "same@example.com");
            Customer right = new("Same", "same@example.com");
            Console.WriteLine($"Default class equality is identity-based: {left.Equals(right)}");
            Console.WriteLine($"Reference equality: {ReferenceEquals(left, right)}");

            Console.WriteLine("An object remains alive while reachable; the garbage collector reclaims unreachable objects.");
            Console.WriteLine("A class does not need manual delete or free operations in normal managed C# code.");
            Console.WriteLine("Override Equals and GetHashCode, or use a record, when value-based equality is required.");
            Console.WriteLine();
        }

        private static void ExplainInterviewRules()
        {
            Console.WriteLine("--- Interview rules ---");
            Console.WriteLine("1. A class is a reference type; each new expression normally creates a separate object.");
            Console.WriteLine("2. A reference variable can be null and can point to the same object as another variable.");
            Console.WriteLine("3. Constructors initialize objects; finalizers are rarely needed and should not manage ordinary resources.");
            Console.WriteLine("4. Use IDisposable and using for deterministic cleanup of unmanaged resources.");
            Console.WriteLine("5. private, protected, internal, and public control accessibility.");
            Console.WriteLine("6. sealed prevents inheritance; abstract prevents direct instantiation and defines an incomplete base type.");
            Console.WriteLine("7. static members are type-level; instance members belong to each object.");
            Console.WriteLine("8. Class assignment is shallow reference copying; it is not a deep copy.");
            Console.WriteLine();
        }

        private sealed class Customer(string name, string email)
        {
            public string Name { get; set; } = name;
            public string Email { get; } = email;
            public bool IsActive { get; set; }

            public string GetDisplayName() => $"{Name} <{Email}>";
        }

        private sealed class BankAccount(string accountNumber, decimal openingBalance)
        {
            private decimal _balance = openingBalance;

            public string AccountNumber { get; } = accountNumber;
            public decimal Balance => _balance;
            public string BalanceDescription => _balance >= 0 ? "Credit balance" : "Overdrawn";

            public void Deposit(decimal amount)
            {
                if (amount <= 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(amount));
                }

                _balance += amount;
            }

            public void Withdraw(decimal amount)
            {
                if (amount <= 0 || amount > _balance)
                {
                    throw new ArgumentOutOfRangeException(nameof(amount));
                }

                _balance -= amount;
            }
        }

        private sealed class Temperature(int celsius)
        {
            private int _celsius = Validate(celsius);

            public int Celsius => _celsius;

            public void Increase(int degrees) => SetCelsius(_celsius + degrees);

            public void SetCelsius(int value) => _celsius = Validate(value);

            private static int Validate(int value)
            {
                if (value < -273)
                {
                    throw new ArgumentOutOfRangeException(nameof(value), "Temperature cannot be below absolute zero.");
                }

                return value;
            }
        }

        private sealed class Counter
        {
            public static int TotalCreated { get; private set; }
            public int InstanceCount { get; private set; }

            public Counter() => TotalCreated++;

            public void Increment() => InstanceCount++;

            public static bool IsPositive(int value) => value > 0;
        }
    }
}
