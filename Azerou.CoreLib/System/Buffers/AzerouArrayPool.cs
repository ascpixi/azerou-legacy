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
        readonly List<T[]?> availableArrays = new();
        readonly LinkedList<int> takenIndexes = new();

        public override T[] Rent(int minimumLength)
        {
            lock (availableArrays) {
                for (int i = availableArrays.Count - 1; i >= 0; i--) {
                    var available = availableArrays[i];

                    if (available != null && available.Length > minimumLength) {
                        availableArrays[i] = null;

                        lock(takenIndexes) {
                            takenIndexes.AddLast(i);
                        }

                        return available;
                    }
                }

                lock (takenIndexes) {
                    takenIndexes.AddLast(availableArrays.Count);
                    availableArrays.Add(null);
                }
            }

            return new T[minimumLength];
        }

        public override void Return(T[] array, bool clearArray = false)
        {
            lock (availableArrays) {
                availableArrays[takenIndexes.Last!.Value] = array;
                takenIndexes.RemoveLast();
            }
        }
    }
}
