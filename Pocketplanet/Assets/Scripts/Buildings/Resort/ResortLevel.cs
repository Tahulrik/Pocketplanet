namespace Buildings
{
	internal sealed class ResortLevel
	{
		public const int ExtraHealth = 60;

		public static readonly ResortLevel GrandHotel = new("Grand hotel", "Grand hotel", "Grand hotel", guests: 12, price: UpgradePrice.ThirdLevel, next: null);
		public static readonly ResortLevel Hotel = new("Ski hotel", "Beach hotel", "Country hotel", guests: 8, price: UpgradePrice.SecondLevel, next: GrandHotel);
		public static readonly ResortLevel Lodge = new("Ski lodge", "Beach house", "Country house", guests: 4, price: 0, next: Hotel);

		readonly string skiName;
		readonly string beachName;
		readonly string countryName;
		readonly int fullPrice;

		public int Guests { get; }
		public int Price => UpgradePrice.Today(fullPrice);
		public ResortLevel Next { get; }
		public ResortLevel Previous => this == GrandHotel ? Hotel : this == Hotel ? Lodge : null;

		ResortLevel(string skiName, string beachName, string countryName, int guests, int price, ResortLevel next)
		{
			this.skiName = skiName;
			this.beachName = beachName;
			this.countryName = countryName;
			Guests = guests;
			fullPrice = price;
			Next = next;
		}

		public string NameOf(ResortKind kind) => kind switch
		{
			ResortKind.Beach => beachName,
			ResortKind.Country => countryName,
			ResortKind.Desert => this == Lodge ? "Desert lodge" : this == Hotel ? "Desert hotel" : "Desert grand hotel",
			_ => skiName
		};
	}
}
