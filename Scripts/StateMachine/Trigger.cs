namespace Assets.Scripts.StateMachine
{
    public class Trigger<T>
    {
        private T _defaultValue;
        private T _currentValue;

        public Trigger()
        {
            _defaultValue = default(T);
        }

        public Trigger(T defaultValue) 
        {
            _defaultValue = defaultValue; 
        }
        public T Peek()
        {
            return _currentValue;
        }
        public T Get()
        {
            T value = _currentValue;
            _currentValue = _defaultValue;
            return value;
        }
        public void Set(T value)
        {
            _currentValue = value;
        }
    }
}
