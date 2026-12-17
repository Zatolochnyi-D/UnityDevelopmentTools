using Zenject;

namespace DenZ.DevelopmentTools.StateMachines.Simple
{
    public abstract class PlainStateMachine<TSelf> : IInitializable, ITickable where TSelf : PlainStateMachine<TSelf>
    {
        protected State<TSelf> _currentState;

        public PlainStateMachine() => _currentState = GetInitialState();
        
        protected abstract State<TSelf> GetInitialState();

        public void SwitchState(State<TSelf> newState)
        {
            _currentState.OnStateExit();
            _currentState = newState;
            _currentState.OnStateEnter();
        }

        public virtual void Initialize() => _currentState.OnStateEnter();
        public void Tick() => _currentState.Update();
    }
}