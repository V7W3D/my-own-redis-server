/*
void Greet()
{
    int count = 10;
    Console.WriteLine($"A {count}");
    count++;
    // PAUSE
    Console.WriteLine($"B {count}");
    count++;
    // PAUSE
    Console.WriteLine($"C {count}");
}

The idea is to make the above function really return at each PAUSE, then pick up where it left off
on the next call as in:

var sm = new StateMachine();
sm.MoveNext();                        // A 10
Console.WriteLine("doing other things");
sm.MoveNext();                        // B 11
sm.MoveNext();                        // C 12

Rules: no async, no yield, no threads, and only one public method, MoveNext().
*/

var sm = new StateMachine();
sm.MoveNext();
Console.WriteLine($"main is free, thread {Environment.CurrentManagedThreadId}");
Console.ReadLine();   // keeps the program alive

internal class StateMachine
{
    private int _count = 10;
    private int _step = 0;

    private void Greet()
    {
        switch(_step){
            case 0:
                Console.WriteLine($"A {_count}");
                _count++;
                // PAUSE
                _step++;
                Task.Delay(1000).GetAwaiter().OnCompleted(MoveNext);
                break;
            case 1:
                Console.WriteLine($"B {_count}");
                _count++;
                // PAUSE
                _step++;
                Task.Delay(1000).GetAwaiter().OnCompleted(MoveNext);
                break;
            case 2:
                Console.WriteLine($"C {_count}");
                _step++;
                break;
            default:
                break;
        }
    }
    public void MoveNext()
    {
        Console.WriteLine($"thread {Environment.CurrentManagedThreadId}");
        Greet();
    }
}

