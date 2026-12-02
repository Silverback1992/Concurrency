using System.Runtime.CompilerServices;

int number = 42;

Console.WriteLine($"Before await: thread {Environment.CurrentManagedThreadId,2} | address of 'number': 0x{AddressOf(ref number):X}");

await Task.Delay(100);

Console.WriteLine($"After await:  thread {Environment.CurrentManagedThreadId,2} | address of 'number': 0x{AddressOf(ref number):X}");

Console.WriteLine($"Value is still: {number}");


// Returns the memory address of whatever variable you pass in by ref
static unsafe nint AddressOf(ref int variable) => (nint)Unsafe.AsPointer(ref variable);
