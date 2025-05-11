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

        public static Optional<T> Of(T item) => new Optional<T>(item);
        public static Optional<T> Empty() => new Optional<T>();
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
