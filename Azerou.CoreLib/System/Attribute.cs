namespace System
{
    /// <summary>
    /// Represents the base class for custom attributes.
    /// </summary>
	[AttributeUsage(AttributeTargets.All, AllowMultiple = false, Inherited = true)]
    public abstract class Attribute
    {
    }

	/// <summary>
	/// Specifies the usage of another attribute class.
	/// </summary>
	[AttributeUsage(AttributeTargets.Class, Inherited = true)]
	public sealed class AttributeUsageAttribute : Attribute
	{
		/// <summary>
		/// Gets a set of values identifying which program elements that the indicated attribute can be applied to.
		/// </summary>
		public AttributeTargets ValidOn { get; set; }

		/// <summary>
		/// Gets or sets a <see langword="bool"/> value indicating whether more than one instance of the indicated attribute can be specified for a single program element.
		/// </summary>
		public bool AllowMultiple { get; set; }

		/// <summary>
		/// Gets or sets a <see langword="bool"/> value that determines whether the indicated attribute is inherited by derived classes and overriding members.
		/// </summary>
		public bool Inherited { get; set; }

		/// <summary>
		/// Initializes a new instance of the <see cref="AttributeUsageAttribute"/> class with the specified list of <see cref="AttributeTargets"/>, the <see cref="AllowMultiple"/> value, and the <see cref="Inherited"/> value.
		/// </summary>
		/// <param name="validOn">The set of values combined using a bitwise OR operation to indicate which program elements are valid.</param>
		public AttributeUsageAttribute(AttributeTargets validOn)
		{
			ValidOn = validOn;
			Inherited = true;
		}

		public AttributeUsageAttribute(AttributeTargets validOn, bool allowMultiple, bool inherited)
		{
			ValidOn = validOn;
			AllowMultiple = allowMultiple;
			Inherited = inherited;
		}
	}

    /// <summary>
    /// Specifies the application elements on which it is valid to apply an attribute.
    /// </summary>
    [Flags]
	public enum AttributeTargets
	{
		/// <summary>
		/// Attribute can be applied to an assembly.
		/// </summary>
		Assembly = 0x0001,

		/// <summary>
		/// Attribute can be applied to a module.
		/// </summary>
		Module = 0x0002,

		/// <summary>
		/// Attribute can be applied to a class.
		/// </summary>
		Class = 0x0004,

		/// <summary>
		/// Attribute can be applied to a structure; that is, a value type.
		/// </summary>
		Struct = 0x0008,

		/// <summary>
		/// Attribute can be applied to an enumeration.
		/// </summary>
		Enum = 0x0010,

		/// <summary>
		/// Attribute can be applied to a constructor.
		/// </summary>
		Constructor = 0x0020,

		/// <summary>
		/// Attribute can be applied to a method.
		/// </summary>
		Method = 0x0040,

		/// <summary>
		/// Attribute can be applied to a property.
		/// </summary>
		Property = 0x0080,

		/// <summary>
		/// Attribute can be applied to a field.
		/// </summary>
		Field = 0x0100,

		/// <summary>
		/// Attribute can be applied to an event.
		/// </summary>
		Event = 0x0200,

		/// <summary>
		/// Attribute can be applied to an interface.
		/// </summary>
		Interface = 0x0400,

		/// <summary>
		/// Attribute can be applied to a parameter.
		/// </summary>
		Parameter = 0x0800,

		/// <summary>
		/// Attribute can be applied to a delegate.
		/// </summary>
		Delegate = 0x1000,

		/// <summary>
		/// Attribute can be applied to a return value.
		/// </summary>
		ReturnValue = 0x2000,

		/// <summary>
		/// Attribute can be applied to a generic parameter. Currently, this attribute can be applied only in C#, Microsoft intermediate language (MSIL), and emitted code.
		/// </summary>
		GenericParameter = 0x4000,

		/// <summary>
		/// Attribute can be applied to any application element.
		/// </summary>
		All = Assembly | Module | Class | Struct | Enum | Constructor |
						Method | Property | Field | Event | Interface | Parameter |
						Delegate | ReturnValue | GenericParameter
	}
}
