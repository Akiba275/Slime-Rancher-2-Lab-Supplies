namespace MaterialShop;

public sealed class BalanceUndo
{
    public int Target { get; set; }
    public int Limit { get; set; }
    public int? Due { get; set; }

    public BalanceUndo(int target, int limit) => (Target, Limit) = (target, limit);

    internal bool IsValid => Target >= 0 && Limit >= 0 && (Due == null || Due >= 0 && Due <= Limit);

    internal void Restore(bool credit, Func<int> read, Action<int, int> write)
    {
        if (Due == 0) return;
        // Measure the outstanding change against Target, capped at this transaction's Limit.
        int Outstanding(int current) => (int)Math.Clamp(credit ? (long)Target - current : (long)current - Target, 0, Limit);
        int before = read();
        int amount = Due ?? Outstanding(before);
        Due = amount;
        if (amount == 0) return;
        long after = credit ? (long)before + amount : (long)before - amount;
        if (after is < 0 or > int.MaxValue) return;

        // Save Target before the native write so even a save inside write can be reconciled.
        Target = (int)after;
        Limit = amount;
        Due = null;
        try { write(before, Target); }
        finally { Due = Outstanding(read()); }
    }
}

public sealed record TradeRecovery(string Key, BalanceUndo Wallet, BalanceUndo Refinery);
