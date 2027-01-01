internal sealed class VaultYard : BuriedYard<Vault>
{
    internal VaultYard(BuriedGround ground) : base(ground, "Vault") { }

    /// <summary>How many points all of them hold.</summary>
    internal int Room => RoomBefore(null);

    internal int RoomBefore(Vault last)
    {
        int room = 0;
        for (int i = 0; i < All.Count && All[i] != last; i++)
            if (All[i].Standing)
                room += All[i].Room;
        return room;
    }
}
