using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace System
{
    /// <summary>
    /// Provides constants and static methods for trigonometric, logarithmic, and other common mathematical functions.
    /// </summary>
    public static unsafe class Math
    {
        /// <summary>
        /// Represents the ratio of the circumference of a circle to its diameter, specified by the constant, π.
        /// </summary>
        public const double PI = 3.1415926535897931;

        /// <summary>
        /// Represents the natural logarithmic base, specified by the constant, e.
        /// </summary>
        public const double E = 2.7182818284590451;

        /// <summary>
        /// Represents the number of radians in one turn, specified by the constant, τ.
        /// </summary>
        public const double Tau = 6.2831853071795862;

        private const double log2 = 0.6931471805599453;
        private const double log2_E = 1.44269504088896;
        private const double log2_10 = 3.32192809488736;
        private const double sqrtOf2ByPi = 0.79788456080286535588;

        #region x87 Interfacing Function Imports
        // See fmath.asm in Azerou.NativeLib.
        [DllImport("*")] static extern void _fabsd(double* x);
        [DllImport("*")] static extern void _fyl2xd(double* y, double* x);
        [DllImport("*")] static extern void _fcosd(double* x);
        [DllImport("*")] static extern void _fsind(double* x);
        [DllImport("*")] static extern void _fptand(double* x);
        [DllImport("*")] static extern void _frndintd(double* x);
        [DllImport("*")] static extern void _f2xm1d(double* x);
        #endregion

        #region SSE-based Methods
        [DllImport("*")] static extern double _fclampd(double d, double min, double max);
        [DllImport("*")] static extern double _fmind(double a, double b);
        [DllImport("*")] static extern double _fmaxd(double a, double b);
        [DllImport("*")] static extern double _fsqrtd(double x);
        #endregion

        #region Integer Assembly Routines
        // See intmath.asm in Azerou.NativeLib.
        [DllImport("*")] static extern short _imax_i16(short a, short b);
        [DllImport("*")] static extern short _imin_i16(short a, short b);
        [DllImport("*")] static extern ushort _imax_u16(ushort a, ushort b);
        [DllImport("*")] static extern ushort _imin_u16(ushort a, ushort b);
        [DllImport("*")] static extern int _imax_i32(int a, int b);
        [DllImport("*")] static extern int _imin_i32(int a, int b);
        [DllImport("*")] static extern uint _imax_u32(uint a, uint b);
        [DllImport("*")] static extern uint _imin_u32(uint a, uint b);
        [DllImport("*")] static extern long _imax_i64(long a, long b);
        [DllImport("*")] static extern long _imin_i64(long a, long b);
        [DllImport("*")] static extern ulong _imax_u64(ulong a, ulong b);
        [DllImport("*")] static extern ulong _imin_u64(ulong a, ulong b);

        [DllImport("*")] static extern short _iclamp_i16(short v, short min, short max);
        [DllImport("*")] static extern ushort _iclamp_u16(ushort v, ushort min, ushort max);
        [DllImport("*")] static extern int _iclamp_i32(int v, int min, int max);
        [DllImport("*")] static extern uint _iclamp_u32(uint v, uint min, uint max);
        [DllImport("*")] static extern long _iclamp_i64(long v, long min, long max);
        [DllImport("*")] static extern ulong _iclamp_u64(ulong v, ulong min, ulong max);
        #endregion

        #region Method Group: Min/Max
        /// <summary>
        /// Returns the smaller of two 8-bit signed integers.
        /// </summary>
        /// <param name="a">The first of two 8-bit signed integers to compare.</param>
        /// <param name="b">The second of two 8-bit signed integers to compare.</param>
        /// <returns>Parameter <paramref name="a"/> or <paramref name="b"/>, whichever is smaller.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static sbyte Min(sbyte a, sbyte b) => (a < b) ? a : b;

        /// <summary>
        /// Returns the larger of two 8-bit signed integers.
        /// </summary>
        /// <param name="a">The first of two 8-bit signed integers to compare.</param>
        /// <param name="b">The second of two 8-bit signed integers to compare.</param>
        /// <returns>Parameter <paramref name="a"/> or <paramref name="b"/>, whichever is larger.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static sbyte Max(sbyte a, sbyte b) => (a > b) ? a : b;

        /// <summary>
        /// Returns the smaller of two 8-bit unsigned integers.
        /// </summary>
        /// <param name="a">The first of two 8-bit unsigned integers to compare.</param>
        /// <param name="b">The second of two 8-bit unsigned integers to compare.</param>
        /// <returns>Parameter <paramref name="a"/> or <paramref name="b"/>, whichever is smaller.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static byte Min(byte a, byte b) => (a < b) ? a : b;

        /// <summary>
        /// Returns the larger of two 8-bit unsigned integers.
        /// </summary>
        /// <param name="a">The first of two 8-bit unsigned integers to compare.</param>
        /// <param name="b">The second of two 8-bit unsigned integers to compare.</param>
        /// <returns>Parameter <paramref name="a"/> or <paramref name="b"/>, whichever is larger.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static byte Max(byte a, byte b) => (a > b) ? a : b;

        /// <summary>
        /// Returns the smaller of two 16-bit unsigned integers.
        /// </summary>
        /// <param name="a">The first of two 16-bit unsigned integers to compare.</param>
        /// <param name="b">The second of two 16-bit unsigned integers to compare.</param>
        /// <returns>Parameter <paramref name="a"/> or <paramref name="b"/>, whichever is smaller.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ushort Min(ushort a, ushort b) => _imin_u16(a, b);

        /// <summary>
        /// Returns the larger of two 16-bit unsigned integers.
        /// </summary>
        /// <param name="a">The first of two 16-bit unsigned integers to compare.</param>
        /// <param name="b">The second of two 16-bit unsigned integers to compare.</param>
        /// <returns>Parameter <paramref name="a"/> or <paramref name="b"/>, whichever is larger.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ushort Max(ushort a, ushort b) => _imax_u16(a, b);

        /// <summary>
        /// Returns the smaller of two 16-bit signed integers.
        /// </summary>
        /// <param name="a">The first of two 16-bit signed integers to compare.</param>
        /// <param name="b">The second of two 16-bit signed integers to compare.</param>
        /// <returns>Parameter <paramref name="a"/> or <paramref name="b"/>, whichever is smaller.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static short Min(short a, short b) => _imin_i16(a, b);

        /// <summary>
        /// Returns the larger of two 16-bit signed integers.
        /// </summary>
        /// <param name="a">The first of two 16-bit signed integers to compare.</param>
        /// <param name="b">The second of two 16-bit signed integers to compare.</param>
        /// <returns>Parameter <paramref name="a"/> or <paramref name="b"/>, whichever is larger.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static short Max(short a, short b) => _imax_i16(a, b);

        /// <summary>
        /// Returns the smaller of two 32-bit unsigned integers.
        /// </summary>
        /// <param name="a">The first of two 32-bit unsigned integers to compare.</param>
        /// <param name="b">The second of two 32-bit unsigned integers to compare.</param>
        /// <returns>Parameter <paramref name="a"/> or <paramref name="b"/>, whichever is smaller.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static uint Min(uint a, uint b) => _imin_u32(a, b);

        /// <summary>
        /// Returns the larger of two 32-bit unsigned integers.
        /// </summary>
        /// <param name="a">The first of two 32-bit unsigned integers to compare.</param>
        /// <param name="b">The second of two 32-bit unsigned integers to compare.</param>
        /// <returns>Parameter <paramref name="a"/> or <paramref name="b"/>, whichever is larger.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static uint Max(uint a, uint b) => _imax_u32(a, b);

        /// <summary>
        /// Returns the smaller of two 32-bit signed integers.
        /// </summary>
        /// <param name="a">The first of two 32-bit signed integers to compare.</param>
        /// <param name="b">The second of two 32-bit signed integers to compare.</param>
        /// <returns>Parameter <paramref name="a"/> or <paramref name="b"/>, whichever is smaller.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int Min(int a, int b) => _imin_i32(a, b);

        /// <summary>
        /// Returns the larger of two 32-bit signed integers.
        /// </summary>
        /// <param name="a">The first of two 32-bit signed integers to compare.</param>
        /// <param name="b">The second of two 32-bit signed integers to compare.</param>
        /// <returns>Parameter <paramref name="a"/> or <paramref name="b"/>, whichever is larger.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int Max(int a, int b) => _imax_i32(a, b);

        /// <summary>
        /// Returns the smaller of two 64-bit signed integers.
        /// </summary>
        /// <param name="a">The first of two 64-bit signed integers to compare.</param>
        /// <param name="b">The second of two 64-bit signed integers to compare.</param>
        /// <returns>Parameter <paramref name="a"/> or <paramref name="b"/>, whichever is smaller.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static long Min(long a, long b) => _imin_i64(a, b);

        /// <summary>
        /// Returns the larger of two 64-bit signed integers.
        /// </summary>
        /// <param name="a">The first of two 64-bit signed integers to compare.</param>
        /// <param name="b">The second of two 64-bit signed integers to compare.</param>
        /// <returns>Parameter <paramref name="a"/> or <paramref name="b"/>, whichever is larger.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static long Max(long a, long b) => _imax_i64(a, b);

        /// <summary>
        /// Returns the smaller of two 64-bit unsigned integers.
        /// </summary>
        /// <param name="a">The first of two 64-bit unsigned integers to compare.</param>
        /// <param name="b">The second of two 64-bit unsigned integers to compare.</param>
        /// <returns>Parameter <paramref name="a"/> or <paramref name="b"/>, whichever is smaller.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ulong Min(ulong a, ulong b) => _imin_u64(a, b);

        /// <summary>
        /// Returns the larger of two 64-bit unsigned integers.
        /// </summary>
        /// <param name="a">The first of two 64-bit unsigned integers to compare.</param>
        /// <param name="b">The second of two 64-bit unsigned integers to compare.</param>
        /// <returns>Parameter <paramref name="a"/> or <paramref name="b"/>, whichever is larger.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ulong Max(ulong a, ulong b) => _imax_u64(a, b);

        /// <summary>
        /// Returns the smaller of two double-precision floating-point numbers.
        /// </summary>
        /// <param name="a">The first of two double-precision floating-point numbers to compare.</param>
        /// <param name="b">The second of two double-precision floating-point numbers to compare.</param>
        /// <returns>Parameter <paramref name="a"/> or <paramref name="b"/>, whichever is smaller.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double Min(double a, double b) => _fmind(a, b);

        /// <summary>
        /// Returns the larger of two double-precision floating-point numbers.
        /// </summary>
        /// <param name="a">The first of two double-precision floating-point numbers to compare.</param>
        /// <param name="b">The second of two double-precision floating-point numbers to compare.</param>
        /// <returns>Parameter <paramref name="a"/> or <paramref name="b"/>, whichever is larger.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double Max(double a, double b) => _fmaxd(a, b);
        #endregion

        #region Method Group: Abs/UAbs
        /// <summary>
        /// Returns the absolute value of a 8-bit signed integer.
        /// </summary>
        /// <param name="x">A number that is greater than <see cref="sbyte.MinValue"/>, but less than or equal to <see cref="sbyte.MaxValue"/>.</param>
        /// <returns>A 8-bit signed integer, x, such that 0 ≤ x ≤ <see cref="sbyte.MaxValue"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static sbyte Abs(sbyte x)
        {
            unchecked {
                sbyte mask = (sbyte)(x >> ((sizeof(sbyte) * 8) - 1));
                return (sbyte)((x + mask) ^ mask);
            }
        }

        /// <summary>
        /// Returns the absolute value of a 8-bit signed integer, in the form of an 8-bit unsigned integer.
        /// </summary>
        /// <param name="x">A number that is less than or equal to <see cref="sbyte.MaxValue"/>.</param>
        /// <returns>A 8-bit unsigned integer, x, such that 0 ≤ x ≤ <see cref="sbyte.MaxValue"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static byte UAbs(sbyte x)
        {
            unchecked {
                byte mask = (byte)(x >> ((sizeof(sbyte) * 8) - 1));
                return (byte)((x + mask) ^ mask);
            }
        }

        /// <summary>
        /// Returns the absolute value of a 16-bit signed integer.
        /// </summary>
        /// <param name="x">A number that is greater than <see cref="short.MinValue"/>, but less than or equal to <see cref="short.MaxValue"/>.</param>
        /// <returns>A 16-bit signed integer, x, such that 0 ≤ x ≤ <see cref="short.MaxValue"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static short Abs(short x)
        {
            unchecked {
                short mask = (short)(x >> ((sizeof(short) * 8) - 1));
                return (short)((x + mask) ^ mask);
            }
        }

        /// <summary>
        /// Returns the absolute value of a 16-bit signed integer, in the form of an 16-bit unsigned integer.
        /// </summary>
        /// <param name="x">A number that is less than or equal to <see cref="short.MaxValue"/>.</param>
        /// <returns>A 16-bit unsigned integer, x, such that 0 ≤ x ≤ <see cref="short.MaxValue"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static uint UAbs(short x)
        {
            unchecked {
                ushort mask = (ushort)(x >> ((sizeof(short) * 8) - 1));
                return (ushort)((x + mask) ^ mask);
            }
        }

        /// <summary>
        /// Returns the absolute value of a 32-bit signed integer.
        /// </summary>
        /// <param name="x">A number that is greater than <see cref="int.MinValue"/>, but less than or equal to <see cref="int.MaxValue"/>.</param>
        /// <returns>A 32-bit signed integer, x, such that 0 ≤ x ≤ <see cref="int.MaxValue"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int Abs(int x)
        {
            int mask = x >> ((sizeof(int) * 8) - 1);
            return (x + mask) ^ mask;
        }

        /// <summary>
        /// Returns the absolute value of a 32-bit signed integer, in the form of an 32-bit unsigned integer.
        /// </summary>
        /// <param name="x">A number that is less than or equal to <see cref="int.MaxValue"/>.</param>
        /// <returns>A 32-bit unsigned integer, x, such that 0 ≤ x ≤ <see cref="int.MaxValue"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static uint UAbs(int x)
        {
            uint mask = unchecked((uint)(x >> ((sizeof(uint) * 8) - 1)));
            return ((uint)x + mask) ^ mask;
        }

        /// <summary>
        /// Returns the absolute value of a 64-bit signed integer.
        /// </summary>
        /// <param name="x">A number that is greater than <see cref="long.MinValue"/>, but less than or equal to <see cref="long.MaxValue"/>.</param>
        /// <returns>A 64-bit signed integer, x, such that 0 ≤ x ≤ <see cref="long.MaxValue"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static long Abs(long x)
        {
            long mask = x >> ((sizeof(long) * 8) - 1);
            return (x + mask) ^ mask;
        }

        /// <summary>
        /// Returns the absolute value of a 64-bit signed integer, in the form of an 64-bit unsigned integer.
        /// </summary>
        /// <param name="x">A number that is less than or equal to <see cref="long.MaxValue"/>.</param>
        /// <returns>A 64-bit unsigned integer, x, such that 0 ≤ x ≤ <see cref="long.MaxValue"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ulong UAbs(long x)
        {
            ulong mask = unchecked((ulong)(x >> ((sizeof(long) * 8) - 1)));
            return ((ulong)x + mask) ^ mask;
        }
        #endregion

        #region Method Group: Clamp
        /// <inheritdoc cref="Clamp(int, int, int)"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static sbyte Clamp(sbyte value, sbyte min, sbyte max) => Max(Min(value, max), min);

        /// <inheritdoc cref="Clamp(int, int, int)"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static byte Clamp(byte value, byte min, byte max) => Max(Min(value, max), min);

        /// <inheritdoc cref="Clamp(int, int, int)"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static short Clamp(short value, short min, short max) => _iclamp_i16(value, min, max);

        /// <inheritdoc cref="Clamp(int, int, int)"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ushort Clamp(ushort value, ushort min, ushort max) => _iclamp_u16(value, min, max);

        /// <summary>
        /// Clamps the given value between a range defined by the given minimum integer and maximum integer values. Returns the given value if it is within min and max.
        /// </summary>
        /// <param name="value">The integer value to restrict inside the min-to-max range.</param>
        /// <param name="min">The minimum integer point value to compare against.</param>
        /// <param name="max">The maximum integer point value to compare against.</param>
        /// <returns>The value, clamped to the range of [min, max].</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int Clamp(int value, int min, int max) => _iclamp_i32(value, min, max);

        /// <inheritdoc cref="Clamp(int, int, int)"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static uint Clamp(uint value, uint min, uint max) => _iclamp_u32(value, min, max);

        /// <inheritdoc cref="Clamp(int, int, int)"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static long Clamp(long value, long min, long max) => _iclamp_i64(value, min, max);

        /// <inheritdoc cref="Clamp(int, int, int)"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ulong Clamp(ulong value, ulong min, ulong max) => _iclamp_u64(value, min, max);

        /// <inheritdoc cref="Clamp(int, int, int)"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double Clamp(double value, double min, double max) => _fclampd(value, min, max);
        #endregion

        #region Method Group: Trigonometry
        /// <summary>
        /// Returns the sine of the specified angle.
        /// </summary>
        /// <param name="a">An angle, measured in radians.</param>
        /// <returns>The sine of <paramref name="a"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double Sin(double a)
        {
            _fsind(&a);
            return a;
        }

        /// <summary>
        /// Returns the cosine of the specified angle.
        /// </summary>
        /// <param name="d">An angle, measured in radians.</param>
        /// <returns>The cosine of <paramref name="d"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double Cos(double d)
        {
            _fcosd(&d);
            return d;
        }

        /// <summary>
        /// Returns the tangent of the specified angle.
        /// </summary>
        /// <param name="d">An angle, measured in radians.</param>
        /// <returns>The tangent of <paramref name="d"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double Tan(double d)
        {
            _fptand(&d);
            return d;
        }
        #endregion

        #region Method Group: Hyperbolic
        /// <summary>
        /// Returns the hyperbolic tangent of the specified angle.
        /// </summary>
        /// <param name="x">An angle, measured in radians.</param>
        /// <returns>The hyperbolic tangent of <paramref name="x"/>. If <paramref name="x"/> is equal to NegativeInfinity, this method returns -1. If value is equal to PositiveInfinity, this method returns 1.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double Tanh(double x)
        {
            double e_2x = Pow(E, 2 * x);
            return (e_2x - 1) / (e_2x + 1);
        }
        #endregion

        #region Method Group: Logarithm
        /// <summary>
        /// Returns the base 2 logarithm of a specified number.
        /// </summary>
        /// <param name="n">A number whose logarithm is to be found.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double Log2(double n)
        {
            double y = 1.0;
            _fyl2xd(&y, &n);
            return n;
        }

        /// <summary>
        /// Returns the natural (base <c>e</c>) logarithm of a specified number.
        /// </summary>
        /// <param name="d">The number whose logarithm is to be found.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double Log(double d) => Log2(d) / log2_E;

        /// <summary>
        /// Returns the base 10 logarithm of a specified number.
        /// </summary>
        /// <param name="d">A number whose logarithm is to be found.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double Log10(double d) => Log2(d) / log2_10;

        /// <summary>
        /// Returns the logarithm of a specified number in a specified base.
        /// </summary>
        /// <param name="a">The number whose logarithm is to be found.</param>
        /// <param name="newBase">The base of the logarithm.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double Log(double a, double newBase) => Log2(a) / Log2(newBase);
        #endregion

        #region Method Group: Pow
        /// <inheritdoc cref="Pow(double, double)"/>
        public static double Pow(double x, int y)
        {
            double result = 1;
            bool isNegative = y < 0;
            y = Abs(y);

            while (y > 0) {
                if ((y & 1) == 1) {
                    result *= x;
                }

                x *= x;
                y >>= 1;
            }

            return isNegative ? 1 / result : result;
        }

        /// <inheritdoc cref="Pow(double, double)"/>
        public static double Pow(double x, uint y)
        {
            double result = 1;

            while (y > 0) {
                if ((y & 1) == 1) {
                    result *= x;
                }

                x *= x;
                y >>= 1;
            }

            return result;
        }

        /// <inheritdoc cref="Pow(double, double)"/>
        public static double Pow(double x, long y)
        {
            double result = 1;
            bool isNegative = y < 0;
            y = Math.Abs(y);

            while (y > 0) {
                if ((y & 1) == 1) {
                    result *= x;
                }

                x *= x;
                y >>= 1;
            }

            return isNegative ? 1 / result : result;
        }

        /// <inheritdoc cref="Pow(double, double)"/>
        public static double Pow(double x, ulong y)
        {
            double result = 1;

            while (y > 0) {
                if ((y & 1) == 1) {
                    result *= x;
                }

                x *= x;
                y >>= 1;
            }

            return result;
        }

        /// <summary>
        /// Computes the value of <paramref name="x"/> raised to the power of <paramref name="y"/>.
        /// </summary>
        /// <param name="x">The base number.</param>
        /// <param name="y">The exponent.</param>
        /// <returns>The result of xʸ.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double Pow(double x, double y) => Exp(y * Log(x));
        #endregion

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static unsafe double TwoToPowerOf(double x)
        {
            _f2xm1d(&x);
            return x + 1;
        }

        /// <summary>
        /// Computes the exponential of a specified number.
        /// </summary>
        /// <param name="d">A number specifying the power to which e is raised.</param>
        /// <returns>The result of e raised to the power of d.</returns>
        public static double Exp(double d)
        {
            if (d == 0) {
                return 1;
            }

            double k = (int)((d / log2) + 0.5);
            double z = d - (k * log2);
            double numerator = Tan((z / 2) + 1);
            double denominator = Tan(1 - (z / 2));
            double result = numerator / denominator * sqrtOf2ByPi;

            return result * TwoToPowerOf(k);
        }

        /// <summary>
        /// Returns the absolute value of a double-precision floating-point number.
        /// </summary>
        /// <param name="value">A number that is greater than or equal to Double.MinValue, but less than or equal to Double.MaxValue.</param>
        /// <returns>A double-precision floating-point number, x, such that 0 ≤ x ≤ Double.MaxValue.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double Abs(double value)
        {
            _fabsd(&value);
            return value;
        }

        /// <summary>
        /// Returns the square root of a specified number.
        /// </summary>
        /// <param name="value">The number whose square root is to be found.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double Sqrt(double value) => _fsqrtd(value);

        /// <summary>
        /// Rounds a double-precision floating-point value to the nearest integral value, and rounds midpoint values to the nearest even number.
        /// </summary>
        /// <param name="a">A double-precision floating-point number to be rounded.</param>
        /// <returns>The integer nearest <paramref name="a"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double Round(double a)
        {
            _frndintd(&a);
            return a;
        }

        /// <summary>
        /// Rounds a double-precision floating-point value to the nearest integral value, and rounds midpoint values to the nearest even number.
        /// The resulting value is returned as a 32-bit signed integer.
        /// </summary>
        /// <param name="a">A double-precision floating-point number to be rounded.</param>
        /// <returns>The integer nearest <paramref name="a"/>, as an 32-bit signed integer.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int RoundToInt(double a) => (int)Round(a);
    }
}
