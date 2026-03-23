namespace Kavovar;

public sealed class CoffeeMachine
{
    private readonly List<string> _activityLog = new();
    private ICoffeeMachineState _currentState;

    public CoffeeMachine()
    {
        _currentState = WaitingState.Instance;
        Record($"Stav kávovaru: {_currentState.Name}");
    }

    public string CurrentStateName => _currentState.Name;

    public IReadOnlyList<string> ActivityLog => _activityLog;

    public void PressMainButton()
    {
        Record($"Stisk hlavního tlačítka ve stavu {_currentState.Name}");
        _currentState.HandleMainButton(this);
    }

    public void StartGrinding()
    {
        Record("Začínám mlít kávu.");
        TransitionTo(GrindingState.Instance);
    }

    public void StartPouringHotWater()
    {
        Record("Začínám nalévat horkou vodu.");
        TransitionTo(PouringState.Instance);
    }

    public void FinishDispensing()
    {
        Record("Příprava nápoje byla dokončena.");
        TransitionTo(WaitingState.Instance);
    }

    internal void OpenDrinkMenu()
    {
        Record("Otevírám nabídku nápojů.");
    }

    internal void CancelGrinding()
    {
        Record("Ruším mletí a vracím kávovar do klidového stavu.");
        TransitionTo(WaitingState.Instance);
    }

    internal void IgnoreButtonForSafety()
    {
        Record("Tlačítko je z bezpečnostních důvodů neaktivní.");
    }

    private void TransitionTo(ICoffeeMachineState newState)
    {
        _currentState = newState;
        Record($"Stav kávovaru: {_currentState.Name}");
    }

    private void Record(string message)
    {
        _activityLog.Add(message);
    }
}
