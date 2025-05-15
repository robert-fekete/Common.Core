using System;
using System.Threading.Tasks;

namespace Common.Core.Utils
{
    public class Optional<T>
    {
        private readonly bool isEmpty;
        private readonly T? item;

        private Optional()
        {
            isEmpty = true;
        }

        public Optional(T item)
        {
            isEmpty = false;
            this.item = item;
        }

        public bool IsEmpty => isEmpty;
        public bool IsPresent => !IsEmpty;
        public T Value
        {
            get
            {
                if (isEmpty)
                {
                    throw new InvalidOperationException($"Can't get value on an empty optional");
                }

                return item!;
            }
        }

        public void IfPresent(Action<T> callback)
        {
            if (IsPresent)
            {
                callback(item!);
            }
        }

        public async Task IfPresent(Func<T, Task> callback)
        {
            if (IsPresent)
            {
                await callback(item!);
            }
        }

        public Optional<U> Map<U>(Func<T, U> map)
        {
            return isEmpty ? Optional.Empty<U>() : new Optional<U>(map(item!));
        }

        public T OrElse(T defaultValue)
        {
            return isEmpty ? defaultValue : item!;
        }

        internal static Optional<T> Of(T item) => new Optional<T>(item);
        internal static Optional<T> Empty() => new Optional<T>();
    }

    public static class Optional
    {
        public static Optional<T> Of<T>(T item)
        {
            return Optional<T>.Of(item);
        }

        public static Optional<T> Empty<T>()
        {
            return Optional<T>.Empty();
        }
    }
}
