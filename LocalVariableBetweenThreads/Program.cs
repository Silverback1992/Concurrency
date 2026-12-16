using System.Runtime.CompilerServices;

int number = 42;
var user = new User("Alice");

Print("Before await");

await Task.Delay(100);

Print("After await ");

Console.WriteLine($"Values are still: {number}, {user.Name}");


void Print(string when)
{
    Console.WriteLine(
        $"{when}: thread {Environment.CurrentManagedThreadId,2} | " +
        $"'number' variable: 0x{AddressOf(ref number):X} | " +
        $"'user' variable: 0x{AddressOf(ref user):X} | " +
        $"User object: 0x{AddressOfObject(user):X}");
}

// Address of the VARIABLE itself (the memory slot), works for any type
static unsafe nint AddressOf<T>(ref T variable) => (nint)Unsafe.AsPointer(ref variable);

// Address of the OBJECT a reference points to (= the value stored inside the reference)
static nint AddressOfObject(object obj) => Unsafe.As<object, nint>(ref obj);

record User(string Name);