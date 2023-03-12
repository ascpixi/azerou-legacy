using System;
using System.Collections.Generic;
using System.Text;

namespace Azerou.Graphics
{
    /// <summary>
    /// Represents a 32-bit ARGB color.
    /// </summary>
    public struct Color32ARGB
    {
        /// <summary>
        /// The alpha (transparency) component.
        /// </summary>
        public byte A;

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
        /// Initializes a new instance of the <see cref="Color32ARGB"/>
        /// structure.
        /// </summary>
        /// <param name="a">The alpha (transparency) component.</param>
        /// <param name="r">The red component.</param>
        /// <param name="g">The green component.</param>
        /// <param name="b">The blue component.</param>
        public Color32ARGB(byte a, byte r, byte g, byte b)
        {
            A = a;
            R = r;
            G = g;
            B = b;
        }
    }
}
