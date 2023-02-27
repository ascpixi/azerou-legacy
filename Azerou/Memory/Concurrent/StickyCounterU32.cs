using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;

namespace Azerou.Memory.Concurrent
{
    /// <summary>
    /// A wait-free atomic counter that supports increment and decrement,
    /// such that attempting to increment the counter from zero fails and
    /// does not perform the increment.
    /// <br></br><br></br>
    /// Useful for implementing reference counting, where the underlying
    /// managed memory is freed when the counter hits zero, so that other
    /// racing threads can not increment the counter back up from zero.
    /// </summary>
    /// <remarks>
    /// Assumption: The counter should never go negative. That is, the
    /// user should never decrement the counter by an amount greater
    /// than its current value.
    /// <br></br><br></br>
    /// Note: The counter steals the top two bits of the integer for book-
    /// keeping purposes. Hence the maximum representable value in the
    /// counter is <c>2 ^ (8 * sizeof(uint) - 2) - 1</c>.
    /// </remarks>
    public struct StickyCounterU32
    {
        volatile uint x;

        const uint ZeroFlag = (1u << (sizeof(uint) * 8 - 1));
        const uint ZeroPendingFlag = (1u << (sizeof(uint) * 8 - 2));

        /// <summary>
        /// Constructs a new instance of the <see cref="StickyCounterU32"/> structure
        /// with the given value.
        /// </summary>
        public StickyCounterU32(uint value)
        {
            x = value;
        }

        /// <summary>
        /// Increment the counter by the given amount if the counter is not zero.
        /// </summary>
        /// <returns><see langword="true"/> if the increment was successful, i.e., the counter was not stuck at zero; <see langword="false"/> if the counter was zero.</returns>
        public bool Increment(uint arg)
        {
            var val = Interlocked.FetchAdd(ref x, arg);
            return (val & ZeroFlag) == 0;
        }

        uint FetchSub(uint arg)
        {
            return Interlocked.FetchAdd(ref x, unchecked((uint)(-(int)arg)));
        }

        /// <summary>
        /// Decrement the counter by the given amount. The counter must initially be
        /// at least this amount, i.e., it is not permitted to decrement the counter
        /// to a negative number.
        /// </summary>
        /// <returns><see langword="true"/> if the counter was decremented to zero; <see langword="false"/> if the counter was not decremented to zero.</returns>
        public bool Decrement(uint arg)
        {
            if(FetchSub(arg) == arg) {
                var expected = Interlocked.CompareExchange(ref x, ZeroFlag, 0);
                if (expected == 0) {
                    // if the actual value before the compare-and-exchange of x is 0, that
                    // means that the comparison has succeeded
                    return true;
                } else if (((expected & ZeroPendingFlag) != 0) && (Interlocked.Exchange(ref x, ZeroFlag) & ZeroPendingFlag) != 0) {
                    return true;
                }
            }

            return false;
        }

        bool CompareExchangeStrong(ref uint expected, uint desired)
        {
            var v = Interlocked.CompareExchange(ref x, desired, expected);
            if(v != expected) {
                expected = v;
                return false;
            }

            return true;
        }

        /// <summary>
        /// Loads the current value of the counter. If the current value is zero, it is guaranteed
        /// to remain zero until the counter is reset.
        /// </summary>
        public uint Load()
        {
            // https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/language-specification/variables#96-atomicity-of-variable-references
            //    "Reads and writes of the following data types shall be atomic:
            //     bool, char, byte, sbyte, short, ushort, uint, int, float,
            //     and reference types. [...]"
            var val = x;
            if (val == 0 && CompareExchangeStrong(ref val, ZeroFlag | ZeroPendingFlag))
                return 0;

            return ((val & ZeroFlag) != 0) ? 0 : val;
        }

        /// <summary>
        /// Resets the value of the counter to the given value. This may be called when the counter
        /// is zero to bring it back to a non-zero value.
        /// <br></br><br></br>
        /// It is not permitted to race with an increment or decrement.
        /// </summary>
        public void Reset(uint desired)
        {
            x = desired == 0 ? ZeroFlag : desired;
        }
    }
}
