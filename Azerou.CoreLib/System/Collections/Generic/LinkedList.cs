using System;
using System.Collections.Generic;
using System.Text;

namespace System.Collections.Generic
{
    public class LinkedList<T>
    {
        LinkedListNode<T>? begin;
        LinkedListNode<T>? end;

        public void Add(T value)
        {
            var node = new LinkedListNode<T>(value);

            if (end != null) {
                end.SetNext(node);
            } else {
                begin = node;
                end = node;
            }
        }
    }

    public class LinkedListNode<T>
    {
        T? value;
        LinkedListNode<T>? next;

        public T? Value => value;
        public LinkedListNode<T>? Next => next;

        public LinkedListNode(T? value) {
            this.value = value;
        }

        internal void SetNext(LinkedListNode<T> next)
        {
            if(next == this) {
                throw new InvalidOperationException("An attempted circular next node linked list reference assignment has been made.");
            }
            this.next = next;
        }
    }
}
