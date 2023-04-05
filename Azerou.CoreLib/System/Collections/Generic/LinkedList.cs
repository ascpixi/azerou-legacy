// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Diagnostics;

namespace System.Collections.Generic
{
    /// <summary>
    /// Represents a doubly linked list.
    /// </summary>
    public class LinkedList<T> : ICollection<T>, ICollection
    {
        internal LinkedListNode<T>? head;
        internal int count;

        /// <summary>
        /// Initializes a new instance of the <see cref="LinkedList{T}"/> class that is empty.
        /// </summary>
        public LinkedList()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="LinkedList{T}"/> class that contains elements
        /// copied from the specified <see cref="IEnumerable"/> and has sufficient capacity to
        /// accommodate the number of elements copied.
        /// </summary>
        /// <param name="collection">The <see cref="IEnumerable"/> whose elements are copied to the new <see cref="LinkedList{T}"/>.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="collection"/> is <see langword="null"/>.</exception>
        public LinkedList(IEnumerable<T> collection)
        {
            if (collection == null)
                throw new ArgumentNullException(nameof(collection));

            foreach (T item in collection) {
                AddLast(item);
            }
        }

        /// <summary>
        /// Gets the number of nodes actually contained in the <see cref="LinkedList{T}"/>.
        /// </summary>
        public int Count => count;

        /// <summary>
        /// Gets the first node of the <see cref="LinkedList{T}"/>.
        /// </summary>
        public LinkedListNode<T>? First => head;

        /// <summary>
        /// Gets the last node of the <see cref="LinkedList{T}"/>.
        /// </summary>
        public LinkedListNode<T>? Last => head?.prev;

        bool ICollection<T>.IsReadOnly => false;

        void ICollection<T>.Add(T value)
        {
            AddLast(value);
        }

        /// <summary>
        /// Adds a new node containing the specified value after the specified existing node in the <see cref="LinkedList{T}"/>.
        /// </summary>
        /// <param name="node">The <see cref="LinkedListNode{T}"/> after which to insert a new <see cref="LinkedListNode{T}"/> containing <paramref name="value"/>.</param>
        /// <param name="value">The value to add to the <see cref="LinkedList{T}"/>.</param>
        /// <returns>The new <see cref="LinkedListNode{T}"/> containing <paramref name="value"/>.</returns>
        public LinkedListNode<T> AddAfter(LinkedListNode<T> node, T value)
        {
            ValidateNode(node);
            var result = new LinkedListNode<T>(node.list!, value);
            InternalInsertNodeBefore(node.next!, result);
            return result;
        }

        /// <summary>
        /// Adds the specified new node after the specified existing node in the <see cref="LinkedList{T}"/>.
        /// </summary>
        /// <param name="node">The <see cref="LinkedListNode{T}"/> after which to insert <paramref name="newNode"/>.</param>
        /// <param name="newNode">The new <see cref="LinkedListNode{T}"/> to add to the <see cref="LinkedList{T}"/>.</param>
        public void AddAfter(LinkedListNode<T> node, LinkedListNode<T> newNode)
        {
            ValidateNode(node);
            ValidateNewNode(newNode);
            InternalInsertNodeBefore(node.next!, newNode);
            newNode.list = this;
        }

        /// <summary>
        /// Adds a new node containing the specified value before the specified existing node in the <see cref="LinkedList{T}"/>.
        /// </summary>
        /// <param name="node">The <see cref="LinkedListNode{T}"/> before which to insert a new <see cref="LinkedListNode{T}"/> containing <paramref name="value"/>.</param>
        /// <param name="value">The value to add to the <see cref="LinkedList{T}"/>.</param>
        /// <returns>The new <see cref="LinkedListNode{T}"/> containing <paramref name="value"/>.</returns>
        public LinkedListNode<T> AddBefore(LinkedListNode<T> node, T value)
        {
            ValidateNode(node);
            var result = new LinkedListNode<T>(node.list!, value);
            InternalInsertNodeBefore(node, result);
            if (node == head) {
                head = result;
            }
            return result;
        }

        /// <summary>
        /// Adds the specified new node before the specified existing node in the <see cref="LinkedList{T}"/>.
        /// </summary>
        /// <param name="node">The <see cref="LinkedListNode{T}"/> before which to insert <paramref name="newNode"/>.</param>
        /// <param name="newNode">The new <see cref="LinkedListNode{T}"/> to add to the <see cref="LinkedList{T}"/>.</param>
        public void AddBefore(LinkedListNode<T> node, LinkedListNode<T> newNode)
        {
            ValidateNode(node);
            ValidateNewNode(newNode);
            InternalInsertNodeBefore(node, newNode);
            newNode.list = this;
            if (node == head) {
                head = newNode;
            }
        }

        /// <summary>
        /// Adds a new node containing the specified value at the start of the <see cref="LinkedList{T}"/>.
        /// </summary>
        /// <param name="value">The value to add at the start of the <see cref="LinkedList{T}"/>.</param>
        /// <returns>The new <see cref="LinkedListNode{T}"/> containing <paramref name="value"/>.</returns>
        public LinkedListNode<T> AddFirst(T value)
        {
            var result = new LinkedListNode<T>(this, value);
            if (head == null) {
                InternalInsertNodeToEmptyList(result);
            }
            else {
                InternalInsertNodeBefore(head, result);
                head = result;
            }
            return result;
        }

        /// <summary>
        /// Adds the specified new node at the start of the <see cref="LinkedList{T}"/>.
        /// </summary>
        /// <param name="node">The new <see cref="LinkedListNode{T}"/> to add at the start of the <see cref="LinkedList{T}"/>.</param>
        public void AddFirst(LinkedListNode<T> node)
        {
            ValidateNewNode(node);

            if (head == null) {
                InternalInsertNodeToEmptyList(node);
            }
            else {
                InternalInsertNodeBefore(head, node);
                head = node;
            }
            node.list = this;
        }

        /// <summary>
        /// Adds a new node containing the specified value at the end of the <see cref="LinkedList{T}"/>.
        /// </summary>
        /// <param name="value">The value to add at the end of the <see cref="LinkedList{T}"/>.</param>
        /// <returns>The new <see cref="LinkedListNode{T}"/> containing <paramref name="value"/>.</returns>
        public LinkedListNode<T> AddLast(T value)
        {
            var result = new LinkedListNode<T>(this, value);
            if (head == null) {
                InternalInsertNodeToEmptyList(result);
            }
            else {
                InternalInsertNodeBefore(head, result);
            }
            return result;
        }

        /// <summary>
        /// Adds the specified new node at the end of the <see cref="LinkedList{T}"/>.
        /// </summary>
        /// <param name="node">The new <see cref="LinkedListNode{T}"/> to add at the end of the <see cref="LinkedList{T}"/>.</param>
        public void AddLast(LinkedListNode<T> node)
        {
            ValidateNewNode(node);

            if (head == null) {
                InternalInsertNodeToEmptyList(node);
            }
            else {
                InternalInsertNodeBefore(head, node);
            }
            node.list = this;
        }

        /// <summary>
        /// Removes all nodes from the <see cref="LinkedList{T}"/>.
        /// </summary>
        public void Clear()
        {
            LinkedListNode<T>? current = head;
            while (current != null) {
                LinkedListNode<T> temp = current;
                current = current.Next;
                temp.Invalidate();
            }

            head = null;
            count = 0;
        }

        public bool Contains(T value)
        {
            return Find(value) != null;
        }

        public void CopyTo(T[] array, int index)
        {
            if(array == null) {
                throw new ArgumentNullException(nameof(array));
            }

            if(index < 0) {
                throw new ArgumentOutOfRangeException(nameof(index), index, $"The specified start index {index} is negative.");
            }

            if (index > array.Length) {
                throw new ArgumentOutOfRangeException(nameof(index), index, $"The specified start index {index} is larger than the size of the array {array.Length})");
            }

            if (array.Length - index < Count) {
                throw new ArgumentException($"Insufficient space in the target location ({array.Length - index}) to copy the information ({Count}).");
            }

            LinkedListNode<T>? node = head;
            if (node != null) {
                do {
                    array[index++] = node!.item;
                    node = node.next;
                } while (node != head);
            }
        }

        /// <summary>
        /// Finds the first node that contains the specified value.
        /// </summary>
        /// <param name="value">The value to locate in the <see cref="LinkedList{T}"/>.</param>
        /// <returns>The first <see cref="LinkedListNode{T}"/> that contains the specified value, if found; otherwise, <see langword="null"/>.</returns>
        public LinkedListNode<T>? Find(T value)
        {
            LinkedListNode<T>? node = head;

            if (node != null) {
                if (value != null) {
                    do {
                        if (value.Equals(node!.item)) {
                            return node;
                        }

                        node = node.next;
                    } while (node != head);
                }
                else {
                    do {
                        if (node!.item == null) {
                            return node;
                        }
                        node = node.next;
                    } while (node != head);
                }
            }
            return null;
        }

        /// <summary>
        /// Finds the last node that contains the specified value.
        /// </summary>
        /// <param name="value">The value to locate in the <see cref="LinkedList{T}"/>.</param>
        /// <returns>The last <see cref="LinkedListNode{T}"/> that contains the specified value, if found; otherwise, <see langword="null"/>.</returns>
        public LinkedListNode<T>? FindLast(T value)
        {
            if (head == null)
                return null;

            LinkedListNode<T>? last = head.prev;
            LinkedListNode<T>? node = last;

            if (node != null) {
                if (value != null) {
                    do {
                        if (value.Equals(node!.item)) {
                            return node;
                        }

                        node = node.prev;
                    } while (node != last);
                }
                else {
                    do {
                        if (node!.item == null) {
                            return node;
                        }
                        node = node.prev;
                    } while (node != last);
                }
            }
            return null;
        }

        public Enumerator GetEnumerator() => new Enumerator(this);

        IEnumerator<T> IEnumerable<T>.GetEnumerator() =>
            Count == 0 ? ((IEnumerable<T>)Array.Empty<T>()).GetEnumerator() :
            GetEnumerator();

        public bool Remove(T value)
        {
            LinkedListNode<T>? node = Find(value);
            if (node != null) {
                InternalRemoveNode(node);
                return true;
            }
            return false;
        }

        public void Remove(LinkedListNode<T> node)
        {
            ValidateNode(node);
            InternalRemoveNode(node);
        }

        /// <summary>
        /// Removes the node at the start of the <see cref="LinkedList{T}"/>.
        /// </summary>
        /// <exception cref="InvalidOperationException">The <see cref="LinkedList{T}"/> is empty.</exception>
        public void RemoveFirst()
        {
            if (head == null)
                throw new InvalidOperationException("The LinkedList is empty.");
            
            InternalRemoveNode(head);
        }

        /// <summary>
        /// Removes the node at the end of the <see cref="LinkedList{T}"/>.
        /// </summary>
        /// <exception cref="InvalidOperationException">The <see cref="LinkedList{T}"/> is empty.</exception>
        public void RemoveLast()
        {
            if (head == null) 
                throw new InvalidOperationException("The LinkedList is empty.");
            
            InternalRemoveNode(head.prev!);
        }

        private void InternalInsertNodeBefore(LinkedListNode<T> node, LinkedListNode<T> newNode)
        {
            newNode.next = node;
            newNode.prev = node.prev;
            node.prev!.next = newNode;
            node.prev = newNode;
            count++;
        }

        private void InternalInsertNodeToEmptyList(LinkedListNode<T> newNode)
        {
            Debug.Assert(head == null && count == 0, "LinkedList must be empty when this method is called!");
            newNode.next = newNode;
            newNode.prev = newNode;
            head = newNode;
            count++;
        }

        internal void InternalRemoveNode(LinkedListNode<T> node)
        {
            Debug.Assert(node.list == this, "Deleting the node from another list!");
            Debug.Assert(head != null, "This method shouldn't be called on empty list!");
            if (node.next == node) {
                Debug.Assert(count == 1 && head == node, "this should only be true for a list with only one node");
                head = null;
            }
            else {
                node.next!.prev = node.prev;
                node.prev!.next = node.next;
                if (head == node) {
                    head = node.next;
                }
            }
            node.Invalidate();
            count--;
        }

        internal static void ValidateNewNode(LinkedListNode<T> node)
        {
            if(node == null)
                throw new ArgumentNullException(nameof(node));

            if (node.list != null)
                throw new InvalidOperationException("The LinkedList node already belongs to a LinkedList.");
        }

        internal void ValidateNode(LinkedListNode<T> node)
        {
            if (node == null)
                throw new ArgumentNullException(nameof(node));

            if (node.list != this) {
                throw new InvalidOperationException("The LinkedList node does not belong to current LinkedList.");
            }
        }

        bool ICollection.IsSynchronized => false;

        object ICollection.SyncRoot => this;

        void ICollection.CopyTo(Array array, int index)
        {
            if (array == null)
                throw new ArgumentNullException(nameof(array));

            if (index < 0) {
                throw new ArgumentOutOfRangeException(nameof(index), index, $"The specified start index {index} is negative.");
            }

            if (index > array.Length) {
                throw new ArgumentOutOfRangeException(nameof(index), index, $"The specified start index {index} is larger than the size of the array {array.Length})");
            }

            if (array.Length - index < Count) {
                throw new ArgumentException($"Insufficient space in the target location ({array.Length - index}) to copy the information ({Count}).");
            }

            if (array is T[] tArray) {
                CopyTo(tArray, index);
            }
            else {
                // No need to use reflection to verify that the types are compatible because it isn't 100% correct and we can rely
                // on the runtime validation during the cast that happens below (i.e. we will get an ArrayTypeMismatchException).
                if (array is not object?[] objects) {
                    throw new ArgumentException("Target array type is not compatible with the type of items in the collection.", nameof(array));
                }
                LinkedListNode<T>? node = head;
                if (node != null) {
                    do {
                        objects[index++] = node!.item;
                        node = node.next;
                    } while (node != head);
                }
            }
        }

        IEnumerator IEnumerable.GetEnumerator() => ((IEnumerable<T>)this).GetEnumerator();

        public struct Enumerator : IEnumerator<T>, IEnumerator
        {
            private readonly LinkedList<T> _list;
            private LinkedListNode<T>? _node;
            private readonly int _version;
            private T? _current;
            private int _index;

            internal Enumerator(LinkedList<T> list)
            {
                _list = list;
                _node = list.head;
                _current = default;
                _index = 0;
            }

            public T Current => _current!;

            object? IEnumerator.Current {
                get {
                    if (_index == 0 || (_index == _list.Count + 1)) {
                        throw new InvalidOperationException("Enumeration has either not started or has already finished.");
                    }

                    return Current;
                }
            }

            public bool MoveNext()
            {
                if (_node == null) {
                    _index = _list.Count + 1;
                    return false;
                }

                ++_index;
                _current = _node.item;
                _node = _node.next;
                if (_node == _list.head) {
                    _node = null;
                }
                return true;
            }

            void IEnumerator.Reset()
            {
                _current = default;
                _node = _list.head;
                _index = 0;
            }

            public void Dispose()
            {
            }
        }
    }

    /// <summary>
    /// Represents a node in a <see cref="LinkedList{T}"/>.
    /// </summary>
    public sealed class LinkedListNode<T>
    {
        internal LinkedList<T>? list;
        internal LinkedListNode<T>? next;
        internal LinkedListNode<T>? prev;
        internal T item;

        /// <summary>
        /// Initializes a new instance of the <see cref="LinkedListNode{T}"/> class, containing the specified value.
        /// </summary>
        /// <param name="value">The value to contain in the <see cref="LinkedListNode{T}"/>.</param>
        public LinkedListNode(T value)
        {
            item = value;
        }

        internal LinkedListNode(LinkedList<T> list, T value)
        {
            this.list = list;
            item = value;
        }

        /// <summary>
        /// Gets the <see cref="LinkedList{T}"/> that the <see cref="LinkedListNode{T}"/> belongs to.
        /// </summary>
        public LinkedList<T>? List => list;

        /// <summary>
        /// Gets the next node in the <see cref="LinkedList{T}"/>.
        /// </summary>
        public LinkedListNode<T>? Next {
            get { return next == null || next == list!.head ? null : next; }
        }

        /// <summary>
        /// Gets the previous node in the <see cref="LinkedList{T}"/>.
        /// </summary>
        public LinkedListNode<T>? Previous {
            get { return prev == null || this == list!.head ? null : prev; }
        }

        /// <summary>
        /// Gets the value contained in the node.
        /// </summary>
        public T Value {
            get { return item; }
            set { item = value; }
        }

        /// <summary>
        /// Gets a reference to the value held by the node.
        /// </summary>
        public ref T ValueRef => ref item;

        internal void Invalidate()
        {
            list = null;
            next = null;
            prev = null;
        }
    }
}