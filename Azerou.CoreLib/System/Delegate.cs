namespace System
{
    /// <summary>
    /// Represents a delegate, which is a data structure that refers to a static method or to a class instance and an instance method of that class.
    /// </summary>
    public abstract class Delegate
	{
		protected internal object firstParameter;
		protected internal IntPtr functionPointer;

		protected void InitializeClosedInstance(object firstParameter, IntPtr functionPointer)
		{
			if (firstParameter == null)
				return;

			this.firstParameter = firstParameter;
			this.functionPointer = functionPointer;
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
