using System;

namespace _Project.Develop.Runtime.Utils.Reactive
{
    public interface IReadOnlyVariable<T> where T : IEquatable<T>
    {
        event Action<T, T> Changed;
        T Value { get; }
    }
}
