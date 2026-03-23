namespace Kavovar;

public interface ICoffeeMachineState
{
    string Name { get; }

    void HandleMainButton(CoffeeMachine machine);
}
