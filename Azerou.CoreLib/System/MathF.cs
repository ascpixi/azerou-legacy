using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace System
{
    /// <summary>
    /// Provides constants and static methods for trigonometric, logarithmic, and other common mathematical functions.
    /// </summary>
    public static unsafe class MathF
    {
        /// <summary>
        /// Represents the natural logarithmic base, specified by the constant, <c>e</c>.
        /// </summary>
        public const float E = 2.71828175f;

        /// <summary>
        /// Represents the ratio of the circumference of a circle to its diameter, specified by the constant, π.
        /// </summary>
        public const float PI = 3.14159274f;

        /// <summary>
        /// Represents the number of radians in one turn, specified by the constant, τ.
        /// </summary>
        public const float Tau = 6.28318548f;

        private const float log2 = 0.6931471805599453f;
        private const float log2_E = 1.442695f;
        private const float log2_10 = 3.321928f;
        private const float sqrtOf2ByPi = 0.79788456080286535588f;

        #region x87 Interfacing Function Imports
        // See fmath.asm in Azerou.NativeLib.
        [DllImport("*")] private static extern void _fabs(float* x);
        [DllImport("*")] private static extern void _fyl2x(float* y, float* x);
        [DllImport("*")] private static extern void _fsqrt(float* x);
        [DllImport("*")] private static extern void _fcos(float* x);
        [DllImport("*")] private static extern void _fsin(float* x);
        [DllImport("*")] private static extern void _fptan(float* x);
        [DllImport("*")] private static extern void _frndint(float* x);
        [DllImport("*")] private static extern void _f2xm1(float* x);
        #endregion

        #region SSE-based Methods
        [DllImport("*")] private static extern float _fclamp(float d, float min, float max);
        [DllImport("*")] private static extern float _fmin(float a, float b);
        [DllImport("*")] private static extern float _fmax(float a, float b);
        #endregion

        #region Method Group: Trigonometry
        /// <summary>
        /// Returns the sine of the specified angle.
        /// </summary>
        /// <param name="a">An angle, measured in radians.</param>
        /// <returns>The sine of <paramref name="a"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float Sin(float a)
        {
            _fsin(&a);
            return a;
        }

        /// <summary>
        /// Returns the cosine of the specified angle.
        /// </summary>
        /// <param name="d">An angle, measured in radians.</param>
        /// <returns>The cosine of <paramref name="d"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float Cos(float d)
        {
            _fcos(&d);
            return d;
        }

        /// <summary>
        /// Returns the tangent of the specified angle.
        /// </summary>
        /// <param name="d">An angle, measured in radians.</param>
        /// <returns>The tangent of <paramref name="d"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float Tan(float d)
        {
            _fptan(&d);
            return d;
        }
        #endregion

        #region Method Group: Logarithm
        /// <summary>
        /// Returns the base 2 logarithm of a specified number.
        /// </summary>
        /// <param name="n">A number whose logarithm is to be found.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float Log2(float n)
        {
            float y = 1.0f;
            _fyl2x(&y, &n);
            return n;
        }

        /// <summary>
        /// Returns the natural (base <c>e</c>) logarithm of a specified number.
        /// </summary>
        /// <param name="d">The number whose logarithm is to be found.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float Log(float d) => Log2(d) / log2_E;

        /// <summary>
        /// Returns the base 10 logarithm of a specified number.
        /// </summary>
        /// <param name="d">A number whose logarithm is to be found.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float Log10(float d) => Log2(d) / log2_10;

        /// <summary>
        /// Returns the logarithm of a specified number in a specified base.
        /// </summary>
        /// <param name="a">The number whose logarithm is to be found.</param>
        /// <param name="newBase">The base of the logarithm.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float Log(float a, float newBase) => Log2(a) / Log2(newBase);
        #endregion

        #region Method Group: Pow
        /// <inheritdoc cref="Pow(float, float)"/>
        public static double Pow(float x, int y)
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

        /// <inheritdoc cref="Pow(float, float)"/>
        public static double Pow(float x, uint y)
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

        /// <inheritdoc cref="Pow(float, float)"/>
        public static double Pow(float x, long y)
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

        /// <inheritdoc cref="Pow(float, float)"/>
        public static double Pow(float x, ulong y)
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
        public static float Pow(float x, float y) => Exp(y * Log(x));
        #endregion

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static unsafe float TwoToPowerOf(float x)
        {
            _f2xm1(&x);
            return x + 1;
        }

        /// <summary>
        /// Computes the exponential of a specified number.
        /// </summary>
        /// <param name="d">A number specifying the power to which e is raised.</param>
        /// <returns>The result of e raised to the power of d.</returns>
        public static float Exp(float d)
        {
            if (d == 0) {
                return 1;
            }

            float k = (int)((d / log2) + 0.5);
            float z = d - (k * log2);
            float numerator = Tan((z / 2) + 1);
            float denominator = Tan(1 - (z / 2));
            float result = numerator / denominator * sqrtOf2ByPi;

            return result * TwoToPowerOf(k);
        }

        /// <summary>
        /// Returns the absolute value of a single-precision floating-point number.
        /// </summary>
        /// <param name="value">A number that is greater than or equal to Single.MinValue, but less than or equal to Single.MaxValue.</param>
        /// <returns>A single-precision floating-point number, x, such that 0 ≤ x ≤ Single.MaxValue.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float Abs(float value)
        {
            _fabs(&value);
            return value;
        }

        /// <summary>
        /// Returns the square root of a specified number.
        /// </summary>
        /// <param name="value">The number whose square root is to be found.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float Sqrt(float value)
        {
            _fsqrt(&value);
            return value;
        }

        /// <summary>
        /// Rounds a single-precision floating-point value to the nearest integral value, and rounds midpoint values to the nearest even number.
        /// </summary>
        /// <param name="a">A single-precision floating-point number to be rounded.</param>
        /// <returns>The integer nearest <paramref name="a"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float Round(float a)
        {
            _frndint(&a);
            return a;
        }

        /// <summary>
        /// Rounds a single-precision floating-point value to the nearest integral value, and rounds midpoint values to the nearest even number.
        /// The resulting value is returned as a 32-bit signed integer.
        /// </summary>
        /// <param name="a">A single-precision floating-point number to be rounded.</param>
        /// <returns>The integer nearest <paramref name="a"/>, as an 32-bit signed integer.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int RoundToInt(float a) => (int)Round(a);

        /// <summary>
        /// Returns the smaller of two single-precision floating-point numbers.
        /// </summary>
        /// <param name="a">The first of two single-precision floating-point numbers to compare.</param>
        /// <param name="b">The second of two single-precision floating-point numbers to compare.</param>
        /// <returns>Parameter <paramref name="a"/> or <paramref name="b"/>, whichever is smaller.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float Min(float a, float b) => _fmin(a, b);

        /// <summary>
        /// Returns the larger of two single-precision floating-point numbers.
        /// </summary>
        /// <param name="a">The first of two single-precision floating-point numbers to compare.</param>
        /// <param name="b">The second of two single-precision floating-point numbers to compare.</param>
        /// <returns>Parameter <paramref name="a"/> or <paramref name="b"/>, whichever is larger.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float Max(float a, float b) => _fmax(a, b);

        /// <summary>
        /// Clamps the given value between a range defined by the given minimum real values and maximum real values. Returns the given value if it is within min and max.
        /// </summary>
        /// <param name="value">The integer value to restrict inside the min-to-max range.</param>
        /// <param name="min">The minimum integer point value to compare against.</param>
        /// <param name="max">The maximum integer point value to compare against.</param>
        /// <returns>The value, clamped to the range of [min, max].</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float Clamp(float value, float min, float max) => _fclamp(value, min, max);
    }
}
