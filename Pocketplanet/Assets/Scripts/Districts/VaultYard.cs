internal sealed class VaultYard : BuriedYard<Vault>
{
    internal VaultYard(BuriedGround ground) : base(ground, "Vault") { }

    internal int Standing => StandingBefore(null);

    internal int StandingBefore(Vault last)
    {
        int count = 0;
        for (int i = 0; i < All.Count && All[i] != last; i++)
            if (All[i].Standing)
                count++;
        return count;
    }
}
