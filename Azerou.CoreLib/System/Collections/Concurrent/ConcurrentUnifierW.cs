// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System;
using System.Diagnostics;
using System.Collections;
using System.Collections.Generic;
using Internal.Runtime.CompilerHelpers;
using System.Threading;

namespace System.Collections.Concurrent
{
    internal abstract class ConcurrentUnifierW<K, V> where K : IEquatable<K> where V : class
    {
        private class Node
        {
            public K Key;
            public V Value;
            public Node? Next;

            public Node(K key, V value)
            {
                Key = key;
                Value = value;
            }
        }

        private readonly Node[] _buckets;
        private const int _defaultCapacity = 31;

        protected ConcurrentUnifierW()
            : this(_defaultCapacity)
        { }

        protected ConcurrentUnifierW(int capacity)
        {
            if (capacity < 1)
                throw new ArgumentException("Capacity must be positive.");
            _buckets = new Node[capacity];
        }

        public V GetOrAdd(K key)
        {
            if (key == null)
                throw new ArgumentNullException(nameof(key));

            int hashCode = key.GetHashCode();
            Node[] buckets = _buckets;
            int bucketIndex = hashCode % buckets.Length;

            Node? current = Volatile.Read(ref buckets[bucketIndex]);

            while (current != null) {
                if (current.Key.Equals(key))
                    return current.Value;

                current = current.Next;
            }

            return AddValue(key, bucketIndex);
        }

        private V AddValue(K key, int bucketIndex)
        {
            var newNode = new Node(key, Factory(key));

            while (true) {
                Node head = Volatile.Read(ref _buckets[bucketIndex]);

                newNode.Next = head;
                if (Interlocked.CompareExchange(ref _buckets[bucketIndex], newNode, head) == head)
                    return newNode.Value;

                // Lost the race to add the node to the bucket, retry
            }
        }

        protected abstract V Factory(K key);
    }
}