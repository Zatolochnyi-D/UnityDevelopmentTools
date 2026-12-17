namespace DenZ.DevelopmentTools.StateMachines.Simple
{
    public abstract class State<T> where T : PlainStateMachine<T>
    {
        protected T _parent;

        public State(T parent) => _parent = parent;

        protected void SwitchState(State<T> newState) => _parent.SwitchState(newState);

        public virtual void OnStateEnter() { }
        public virtual void Update() { }
        public virtual void OnStateExit() { }
    }
}