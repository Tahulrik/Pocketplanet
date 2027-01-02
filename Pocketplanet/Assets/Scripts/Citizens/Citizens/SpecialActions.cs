using System;
using System.Globalization;
using Saving;

namespace Citizens
{
	internal sealed class SpecialActions
	{
		const long RechargeSeconds = 24 * 60 * 60;
		readonly int capacity;
		int used;
		long readyAt;
		static long Now => DateTimeOffset.UtcNow.ToUnixTimeSeconds();

		internal SpecialActions(int capacity) => this.capacity = capacity;

		internal bool Ready => used < capacity || RemainingAt(Now) > 0;
		internal bool TryUse() => UseAt(Now);

		internal int RemainingAt(long now)
		{
			if (used == capacity && now >= readyAt)
				used = 0;
			return capacity - used;
		}

		internal bool UseAt(long now)
		{
			if (RemainingAt(now) == 0)
				return false;
			if (++used == capacity)
				readyAt = now + RechargeSeconds;
			return true;
		}

		internal string Describe()
		{
			long now = Now;
			int left = RemainingAt(now);
			if (left > 0)
				return $"{left}/{capacity} ready";
			long minutes = (readyAt - now + 59) / 60;
			return $"Ready in {minutes / 60}h {minutes % 60}m";
		}

		internal void Save(SavedValues to, string key)
		{
			if (used == 0)
				return;
			to.Set(key, used);
			if (used == capacity)
				to.Set(key + "Until", readyAt.ToString(CultureInfo.InvariantCulture));
		}

		internal void Load(SavedValues from, string key)
		{
			used = Math.Clamp(from.Whole(key), 0, capacity);
			if (used == capacity)
				long.TryParse(from.Text(key + "Until"), NumberStyles.Integer, CultureInfo.InvariantCulture, out readyAt);
		}
	}
}
