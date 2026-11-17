using System;
namespace BZ2TerrainEditor
{
	/// <summary>
	/// Represents a RGB color triplet.
	/// </summary>
	public struct RGB : IEquatable<RGB>
	{
		#region Fields

		public byte R;
		public byte G;
		public byte B;

		#endregion

		#region Constructors

		/// <summary>
		/// Creates a new RGB.
		/// </summary>
		public RGB(byte r, byte g, byte b)
		{
			this.R = r;
			this.G = g;
			this.B = b;
		}

		#endregion

		#region Methods

		public bool Equals(RGB other) => R == other.R && G == other.G && B == other.B;
		public override bool Equals(object obj) => obj is RGB other && Equals(other);
		public override int GetHashCode() => (R << 16) | (G << 8) | B;
		public static bool operator ==(RGB a, RGB b) => a.Equals(b);
		public static bool operator !=(RGB a, RGB b) => !a.Equals(b);

		#endregion
	}
}
