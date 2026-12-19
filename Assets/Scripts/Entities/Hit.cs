using UnityEngine;

public readonly struct Hit
{
    public readonly int Amount;
    public readonly Vector3 Direction;
    public readonly string Title;
    public readonly Sprite Icon;

    public Hit(int amount, Vector3 direction, string title, Sprite icon)
    {
        Amount = amount;
        Direction = direction;
        Title = title;
        Icon = icon;
    }
}
