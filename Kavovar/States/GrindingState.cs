namespace Kavovar;

public sealed class GrindingState : ICoffeeMachineState
{
    public static GrindingState Instance { get; } = new();

    private GrindingState()
    {
    }

    public string Name => "Mletí kávy";

    public void HandleMainButton(CoffeeMachine machine)
    {
        machine.CancelGrinding();
    }
}
