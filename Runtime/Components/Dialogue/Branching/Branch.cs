namespace WealksPlayground.Components.Dialogue.Runtime.Branching {
    public abstract class Branch<T> {
        // Public properties
        public string Name => name;
        public T Value => GetValue();

        // Private variables
        private readonly string name;

        public Branch(string name) {
            this.name = name;
        }

        protected abstract T GetValue();
    }
}
