using System;
using System.Collections.Generic;
using System.Text;

namespace Azerou.Graphics
{
    /// <summary>
    /// Represents a 24-bit RGB color.
    /// </summary>
    public partial struct Color24RGB
    {
        /// <summary>
        /// The red component.
        /// </summary>
        public byte R;

        /// <summary>
        /// The green component.
        /// </summary>
        public byte G;

        /// <summary>
        /// The blue component.
        /// </summary>
        public byte B;

        /// <summary>
        /// Initializes a new instance of the <see cref="Color32RGB"/>
        /// structure.
        /// </summary>
        /// <param name="r">The red component.</param>
        /// <param name="g">The green component.</param>
        /// <param name="b">The blue component.</param>
        public Color24RGB(byte r, byte g, byte b)
        {
            R = r;
            G = g;
            B = b;
        }

        public static implicit operator Color32ARGB(Color24RGB rgb) => new(255, rgb.R, rgb.G, rgb.B);
    }
}
