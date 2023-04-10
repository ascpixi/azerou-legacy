namespace System
{
    public interface ITuple
    {
        /// <summary>
        /// The number of positions in this data structure.
        /// </summary>
        int Length { get; }

        /// <summary>
        /// Get the element at position <param name="index"/>.
        /// </summary>
        object? this[int index] { get; }
    }

    /// <summary>
    /// Helper so we can call some tuple methods recursively without knowing the underlying types.
    /// </summary>
    internal interface ITupleInternal : ITuple
    {
        //string ToString();
        //int GetHashCode();
    }

    /// <summary>
    /// Provides static methods for creating tuple objects.
    /// </summary>
    public static class Tuple
    {
        /// <summary>
        /// Creates a new 1-tuple, or singleton.
        /// </summary>
        public static Tuple<T1> Create<T1>(T1 item1)
        {
            return new Tuple<T1>(item1);
        }

        /// <summary>
        /// Creates a new 2-tuple, or pair.
        /// </summary>
        public static Tuple<T1, T2> Create<T1, T2>(T1 item1, T2 item2)
        {
            return new Tuple<T1, T2>(item1, item2);
        }

        /// <summary>
        /// Creates a new 3-tuple, or triple.
        /// </summary>
        public static Tuple<T1, T2, T3> Create<T1, T2, T3>(T1 item1, T2 item2, T3 item3)
        {
            return new Tuple<T1, T2, T3>(item1, item2, item3);
        }

        /// <summary>
        /// Creates a new 4-tuple, or quadruple.
        /// </summary>
        public static Tuple<T1, T2, T3, T4> Create<T1, T2, T3, T4>(T1 item1, T2 item2, T3 item3, T4 item4)
        {
            return new Tuple<T1, T2, T3, T4>(item1, item2, item3, item4);
        }

        /// <summary>
        /// Creates a new 5-tuple, or quintuple.
        /// </summary>
        public static Tuple<T1, T2, T3, T4, T5> Create<T1, T2, T3, T4, T5>(T1 item1, T2 item2, T3 item3, T4 item4, T5 item5)
        {
            return new Tuple<T1, T2, T3, T4, T5>(item1, item2, item3, item4, item5);
        }

        /// <summary>
        /// Creates a new 6-tuple, or sextuple.
        /// </summary>
        public static Tuple<T1, T2, T3, T4, T5, T6> Create<T1, T2, T3, T4, T5, T6>(T1 item1, T2 item2, T3 item3, T4 item4, T5 item5, T6 item6)
        {
            return new Tuple<T1, T2, T3, T4, T5, T6>(item1, item2, item3, item4, item5, item6);
        }

        /// <summary>
        /// Creates a new 7-tuple, or septuple.
        /// </summary>
        public static Tuple<T1, T2, T3, T4, T5, T6, T7> Create<T1, T2, T3, T4, T5, T6, T7>(T1 item1, T2 item2, T3 item3, T4 item4, T5 item5, T6 item6, T7 item7)
        {
            return new Tuple<T1, T2, T3, T4, T5, T6, T7>(item1, item2, item3, item4, item5, item6, item7);
        }

        /// <summary>
        /// Creates a new 8-tuple, or octuple.
        /// </summary>
        public static Tuple<T1, T2, T3, T4, T5, T6, T7, Tuple<T8>> Create<T1, T2, T3, T4, T5, T6, T7, T8>(T1 item1, T2 item2, T3 item3, T4 item4, T5 item5, T6 item6, T7 item7, T8 item8)
        {
            return new Tuple<T1, T2, T3, T4, T5, T6, T7, Tuple<T8>>(item1, item2, item3, item4, item5, item6, item7, new Tuple<T8>(item8));
        }
    }

    /// <summary>
    /// Represents a 1-tuple, or singleton.
    /// </summary>
    public class Tuple<T1> : ITupleInternal, ITuple
    {
        private readonly T1 item1;

        public T1 Item1 => item1;

        public Tuple(T1 item1)
        {
            this.item1 = item1;
        }

        /// <summary>
        /// The number of positions in this data structure.
        /// </summary>
        int ITuple.Length => 1;

        /// <summary>
        /// Get the element at position <param name="index"/>.
        /// </summary>
        object? ITuple.this[int index] => index != 0 ? null : Item1;
    }

    /// <summary>
    /// Represents a 2-tuple, or pair.
    /// </summary>
    public class Tuple<T1, T2> : ITupleInternal, ITuple
    {
        private readonly T1 item1;
        private readonly T2 item2;

        public T1 Item1 => item1;
        public T2 Item2 => item2;

        public Tuple(T1 item1, T2 item2)
        {
            this.item1 = item1;
            this.item2 = item2;
        }

        /// <summary>
        /// The number of positions in this data structure.
        /// </summary>
        int ITuple.Length => 2;

        /// <summary>
        /// Get the element at position <param name="index"/>.
        /// </summary>
        object? ITuple.this[int index] => index switch
        {
            0 => Item1,
            1 => Item2,
            _ => null,
        };
    }

    /// <summary>
    /// Represents a 3-tuple, or triple.
    /// </summary>
    public class Tuple<T1, T2, T3> : ITupleInternal, ITuple
    {
        private readonly T1 item1;
        private readonly T2 item2;
        private readonly T3 item3;

        public T1 Item1 => item1;
        public T2 Item2 => item2;
        public T3 Item3 => item3;

        public Tuple(T1 item1, T2 item2, T3 item3)
        {
            this.item1 = item1;
            this.item2 = item2;
            this.item3 = item3;
        }

        /// <summary>
        /// The number of positions in this data structure.
        /// </summary>
        int ITuple.Length => 3;

        /// <summary>
        /// Get the element at position <param name="index"/>.
        /// </summary>
        object? ITuple.this[int index] => index switch
        {
            0 => Item1,
            1 => Item2,
            2 => Item3,
            _ => null,
        };
    }

    /// <summary>
    /// Represents a 4-tuple, or quadruple.
    /// </summary>
    public class Tuple<T1, T2, T3, T4> : ITupleInternal, ITuple
    {
        private readonly T1 item1;
        private readonly T2 item2;
        private readonly T3 item3;
        private readonly T4 item4;

        public T1 Item1 => item1;
        public T2 Item2 => item2;
        public T3 Item3 => item3;
        public T4 Item4 => item4;

        public Tuple(T1 item1, T2 item2, T3 item3, T4 item4)
        {
            this.item1 = item1;
            this.item2 = item2;
            this.item3 = item3;
            this.item4 = item4;
        }

        /// <summary>
        /// The number of positions in this data structure.
        /// </summary>
        int ITuple.Length => 4;

        /// <summary>
        /// Get the element at position <param name="index"/>.
        /// </summary>
        object? ITuple.this[int index] => index switch
        {
            0 => Item1,
            1 => Item2,
            2 => Item3,
            3 => Item4,
            _ => null,
        };
    }

    /// <summary>
    /// Represents a 5-tuple, or quintuple.
    /// </summary>
    public class Tuple<T1, T2, T3, T4, T5> : ITupleInternal, ITuple
    {
        private readonly T1 item1;
        private readonly T2 item2;
        private readonly T3 item3;
        private readonly T4 item4;
        private readonly T5 item5;

        public T1 Item1 => item1;
        public T2 Item2 => item2;
        public T3 Item3 => item3;
        public T4 Item4 => item4;
        public T5 Item5 => item5;

        public Tuple(T1 item1, T2 item2, T3 item3, T4 item4, T5 item5)
        {
            this.item1 = item1;
            this.item2 = item2;
            this.item3 = item3;
            this.item4 = item4;
            this.item5 = item5;
        }

        /// <summary>
        /// The number of positions in this data structure.
        /// </summary>
        int ITuple.Length => 5;

        /// <summary>
        /// Get the element at position <param name="index"/>.
        /// </summary>
        object? ITuple.this[int index] => index switch
        {
            0 => Item1,
            1 => Item2,
            2 => Item3,
            3 => Item4,
            4 => Item5,
            _ => null,
        };
    }

    /// <summary>
    /// Represents a 6-tuple, or sextuple.
    /// </summary>
    public class Tuple<T1, T2, T3, T4, T5, T6> : ITupleInternal, ITuple
    {
        private readonly T1 item1;
        private readonly T2 item2;
        private readonly T3 item3;
        private readonly T4 item4;
        private readonly T5 item5;
        private readonly T6 item6;

        public T1 Item1 => item1;
        public T2 Item2 => item2;
        public T3 Item3 => item3;
        public T4 Item4 => item4;
        public T5 Item5 => item5;
        public T6 Item6 => item6;

        public Tuple(T1 item1, T2 item2, T3 item3, T4 item4, T5 item5, T6 item6)
        {
            this.item1 = item1;
            this.item2 = item2;
            this.item3 = item3;
            this.item4 = item4;
            this.item5 = item5;
            this.item6 = item6;
        }

        /// <summary>
        /// The number of positions in this data structure.
        /// </summary>
        int ITuple.Length => 6;

        /// <summary>
        /// Get the element at position <param name="index"/>.
        /// </summary>
        object? ITuple.this[int index] => index switch
        {
            0 => Item1,
            1 => Item2,
            2 => Item3,
            3 => Item4,
            4 => Item5,
            5 => Item6,
            _ => null
        };
    }

    /// <summary>
    /// Represents a 7-tuple, or septuple.
    /// </summary>
    public class Tuple<T1, T2, T3, T4, T5, T6, T7> : ITupleInternal, ITuple
    {
        private readonly T1 item1;
        private readonly T2 item2;
        private readonly T3 item3;
        private readonly T4 item4;
        private readonly T5 item5;
        private readonly T6 item6;
        private readonly T7 item7;

        public T1 Item1 => item1;
        public T2 Item2 => item2;
        public T3 Item3 => item3;
        public T4 Item4 => item4;
        public T5 Item5 => item5;
        public T6 Item6 => item6;
        public T7 Item7 => item7;

        public Tuple(T1 item1, T2 item2, T3 item3, T4 item4, T5 item5, T6 item6, T7 item7)
        {
            this.item1 = item1;
            this.item2 = item2;
            this.item3 = item3;
            this.item4 = item4;
            this.item5 = item5;
            this.item6 = item6;
            this.item7 = item7;
        }

        /// <summary>
        /// The number of positions in this data structure.
        /// </summary>
        int ITuple.Length => 7;

        /// <summary>
        /// Get the element at position <param name="index"/>.
        /// </summary>
        object? ITuple.this[int index] => index switch
        {
            0 => Item1,
            1 => Item2,
            2 => Item3,
            3 => Item4,
            4 => Item5,
            5 => Item6,
            6 => Item7,
            _ => null,
        };
    }

    /// <summary>
    /// Represents an n-tuple, where n is 8 or greater.
    /// </summary>
    public class Tuple<T1, T2, T3, T4, T5, T6, T7, TRest> : ITupleInternal, ITuple
    {
        private readonly T1 item1;
        private readonly T2 item2;
        private readonly T3 item3;
        private readonly T4 item4;
        private readonly T5 item5;
        private readonly T6 item6;
        private readonly T7 item7;
        private readonly TRest rest;

        public T1 Item1 => item1;
        public T2 Item2 => item2;
        public T3 Item3 => item3;
        public T4 Item4 => item4;
        public T5 Item5 => item5;
        public T6 Item6 => item6;
        public T7 Item7 => item7;
        public TRest Rest => rest;

#nullable disable // No idea why it has a problem with this constructor specifically
        public Tuple(T1 item1, T2 item2, T3 item3, T4 item4, T5 item5, T6 item6, T7 item7, TRest rest)
        {
            if (rest is not ITupleInternal) {
                return;
            }

            this.item1 = item1!;
            this.item2 = item2!;
            this.item3 = item3!;
            this.item4 = item4!;
            this.item5 = item5!;
            this.item6 = item6!;
            this.item7 = item7!;
            this.rest = rest!;
        }
#nullable enable

        /// <summary>
        /// The number of positions in this data structure.
        /// </summary>
        int ITuple.Length => 7 + (Rest != null ? ((ITupleInternal)Rest).Length : 0);

        /// <summary>
        /// Get the element at position <param name="index"/>.
        /// </summary>
        object? ITuple.this[int index] => index switch
        {
            0 => Item1,
            1 => Item2,
            2 => Item3,
            3 => Item4,
            4 => Item5,
            5 => Item6,
            6 => Item7,
            _ => Rest == null ? null : ((ITupleInternal)Rest)[index - 7],
        };
    }
}