namespace Kavovar;

internal static class Program
{
    private static void Main()
    {
        var machine = new CoffeeMachine();

        machine.PressMainButton();

        machine.StartGrinding();
        machine.PressMainButton();

        machine.StartPouringHotWater();
        machine.PressMainButton();
        machine.FinishDispensing();

        foreach (var entry in machine.ActivityLog)
        {
            Console.WriteLine(entry);
        }
    }
}
