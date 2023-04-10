namespace System.Diagnostics
{
    /// <summary>
    /// Indicates to compilers that a method call or attribute should be ignored unless a specified conditional compilation symbol is defined.
    /// </summary>
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, AllowMultiple = true)]
    public sealed class ConditionalAttribute : Attribute
    {
        private string _conditionString;

        /// <summary>
        /// Initializes a new instance of the <see cref="ConditionalAttribute"/> class.
        /// </summary>
        /// <param name="conditionString">A string that specifies the case-sensitive conditional compilation symbol that is associated with the attribute.</param>
        public ConditionalAttribute(string conditionString)
        {
            _conditionString = conditionString;
        }

        /// <summary>
        /// Gets the conditional compilation symbol that is associated with the ConditionalAttribute attribute.
        /// </summary>
        public string ConditionString {
            get {
                return _conditionString;
            }
        }
    }
}