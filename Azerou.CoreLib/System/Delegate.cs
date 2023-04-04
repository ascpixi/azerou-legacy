using Internal.Runtime.CompilerServices;

namespace System
{
    /// <summary>
    /// Represents a delegate, which is a data structure that refers to a static method or to a class instance and an instance method of that class.
    /// </summary>
    // https://github.com/bflattened/bflat/blob/master/src/zerolib/System/Delegate.cs
    // https://github.com/dotnet/runtime/blob/v7.0.2/src/coreclr/nativeaot/System.Private.CoreLib/src/System/Delegate.cs#L16
    public abstract class Delegate : IEquatable<Delegate>
	{
#pragma warning disable CS8618 // Non-nullable field must contain a non-null value - the compiler will fill in these fields
        internal object _firstParameter;
        internal object _helperObject;
        internal nint _extraFunctionPointerOrData;
        internal IntPtr _functionPointer;
#pragma warning restore CS8618

        #region IL transformer methods
        // These methods have to be defined for the compiler.
        private void InitializeClosedStaticThunk(object firstParameter, IntPtr functionPointer, IntPtr functionPointerThunk)
        {
            _extraFunctionPointerOrData = functionPointer;
            _helperObject = firstParameter;
            _functionPointer = functionPointerThunk;
            _firstParameter = this;
        }

        private void InitializeOpenStaticThunk(object firstParameter, IntPtr functionPointer, IntPtr functionPointerThunk)
        {
            _firstParameter = this;
            _functionPointer = functionPointerThunk;
            _extraFunctionPointerOrData = functionPointer;
        }

        private void InitializeClosedInstance(object firstParameter, IntPtr functionPointer)
        {
            _functionPointer = functionPointer;
            _firstParameter = firstParameter;
        }
        #endregion

        public override int GetHashCode()
        {
            return HashCode.Combine(_firstParameter, _functionPointer);
        }

        public override bool Equals(object? o) => o is Delegate other && Equals(other);

        public bool Equals(Delegate? other)
        {
            if (other == null)
                return false;

            return _firstParameter.Equals(other._firstParameter) &&
                   _functionPointer == other._functionPointer;
        }
    }

    /// <summary>
    /// Represents a multicast delegate; that is, a delegate that can have more than one element in its invocation list.
    /// </summary>
    public abstract class MulticastDelegate : Delegate { }

    /// <summary>
    /// Represents the method that defines a set of criteria and determines whether the specified object meets those criteria.
    /// </summary>
    /// <typeparam name="T">The type of the object to compare.</typeparam>
    /// <param name="obj">The object to compare against the criteria defined within the method represented by this delegate.</param>
    /// <returns><see langword="true"/> if the object meets the criteria defined within the method represented by this delegate; otherwise, <see langword="false"/>.</returns>
    public delegate bool Predicate<T>(T obj);
}
