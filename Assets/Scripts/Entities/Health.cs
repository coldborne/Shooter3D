using System;

public class Health
{
    private readonly int MinValue;
    private readonly int MaxValue;

    private int _value;

    public event Action Died;

    public Health(int minValue, int maxValue)
    {
        MinValue = minValue;
        MaxValue = maxValue;

        _value = MaxValue;
    }

    public bool TryTakeDamage(int damage)
    {
        if (damage < 0)
        {
            return false;
        }

        _value = Math.Max(_value - damage, MinValue);

        if (_value == MinValue)
        {
            Died?.Invoke();
        }

        return true;
    }

    public bool Heal(int healValue)
    {
        if (healValue < 0)
        {
            return false;
        }

        _value = Math.Max(_value + healValue, MaxValue);
        return true;
    }

    public int GetValue()
    {
        return _value;
    }
}
