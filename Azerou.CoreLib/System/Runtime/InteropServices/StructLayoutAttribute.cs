namespace System.Runtime.InteropServices
{
    /// <summary>
    /// Lets you control the physical layout of the data fields of a class or structure in memory.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct, Inherited = false)]
    public sealed class StructLayoutAttribute : Attribute
	{
        /// <summary>
        /// Initializes a new instance of the <see cref="StructLayoutAttribute"/> class
        /// with the specified <see cref="LayoutKind"/> enumeration member.
        /// </summary>
        /// <param name="layoutKind">One of the enumeration values that specifies how the class or structure should be arranged.</param>
		public StructLayoutAttribute(LayoutKind layoutKind)
		{
			Value = layoutKind;
		}

        /// <summary>
        /// Gets the <see cref="LayoutKind"/> value that specifies how the class or structure is arranged.
        /// </summary>
		public LayoutKind Value { get; }

        /// <summary>
        /// Controls the alignment of data fields of a class or structure in memory.
        /// </summary>
		public int Pack;

        /// <summary>
        /// Indicates the absolute size of the class or structure.
        /// </summary>
		public int Size;

        /// <summary>
        /// Indicates whether string data fields within the class should be marshaled as LPWSTR or LPSTR by default.
        /// </summary>
        [Obsolete("This field is ignored in Azerou.")]
		public CharSet CharSet;
	}

    /// <summary>
    /// Controls the layout of an object when exported to unmanaged code.
    /// </summary>
	public enum LayoutKind
	{
        /// <summary>
        /// The members of the object are laid out sequentially, in the
        /// order in which they appear when exported to unmanaged memory.
        /// The members are laid out according to the packing specified in
        /// <see cref="StructLayoutAttribute.Pack"/>, and can be noncontiguous.
        /// </summary>
		Sequential = 0,

        /// <summary>
        /// The precise position of each member of an object in unmanaged
        /// memory is explicitly controlled, subject to the setting of
        /// the <see cref="StructLayoutAttribute.Pack"/> field. Each
        /// member must use the <see cref="FieldOffsetAttribute"/>
        /// to indicate the position of that field within the type.
        /// </summary>
		Explicit = 2,

        /// <summary>
        /// The runtime automatically chooses an appropriate layout for the
        /// members of an object in unmanaged memory. Objects defined with
        /// this enumeration member cannot be exposed outside of managed code.
        /// Attempting to do so generates an exception.
        /// </summary>
		Auto = 3,
	}
}
