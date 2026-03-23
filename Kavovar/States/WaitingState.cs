namespace Kavovar;

public sealed class WaitingState : ICoffeeMachineState
{
    public static WaitingState Instance { get; } = new();

    private WaitingState()
    {
    }

    public string Name => "Čekání";

    public void HandleMainButton(CoffeeMachine machine)
    {
        machine.OpenDrinkMenu();
    }
}
