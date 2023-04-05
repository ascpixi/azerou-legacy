using System;
using System.Collections.Generic;
using System.Text;

namespace System.Buffers
{
    /// <summary>
    /// A customized Azerou array pool implementation.
    /// </summary>
    internal class AzerouArrayPool<T> : ArrayPool<T>
    {
        List<T[]?> availableArrays = new();
        List<int> takenIndexes = new();

        public AzerouArrayPool()
        {
        }

        public override T[] Rent(int minimumLength)
        {
            for (int i = availableArrays.Count - 1; i >= 0; i--) {
                var available = availableArrays[i];

                if (available != null && available.Length > minimumLength) {
                    availableArrays[i] = null;
                    takenIndexes.Add(i);
                    return available;
                }
            }

            takenIndexes.Add(availableArrays.Count);
            availableArrays.Add(null);
            return new T[minimumLength];
        }

        public override void Return(T[] array, bool clearArray = false)
        {
            availableArrays[takenIndexes[^1]] = array;
            takenIndexes.RemoveAt(takenIndexes[^1]);
        }
    }
}
