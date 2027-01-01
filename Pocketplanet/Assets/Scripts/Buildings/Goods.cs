using System;

namespace Buildings
{
	[Flags]
	internal enum Goods { None = 0, Food = 1, Cars = 2, Construction = 4, Haircuts = 8, Electronics = 16 }
}
