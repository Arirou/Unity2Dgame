using System;

public class UpgradeOption
{
    public string label;
    private Action<PlayerStats> applyAction;

    public UpgradeOption(string label, Action<PlayerStats> applyAction)
    {
        this.label = label;
        this.applyAction = applyAction;
    }

    public void Apply(PlayerStats player)
    {
        applyAction?.Invoke(player);
    }
}