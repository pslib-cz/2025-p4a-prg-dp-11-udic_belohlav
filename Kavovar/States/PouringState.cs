namespace Kavovar;

public sealed class PouringState : ICoffeeMachineState
{
    public static PouringState Instance { get; } = new();

    private PouringState()
    {
    }

    public string Name => "Nalévání horké vody";

    public void HandleMainButton(CoffeeMachine machine)
    {
        machine.IgnoreButtonForSafety();
    }
}
