using System;

public class Health
{
    private readonly int MinValue;
    private readonly int MaxValue;

    private int _value;

    public event Action Changed;
    public event Action Died;

    public Health(int minValue, int maxValue)
    {
        MinValue = minValue;
        MaxValue = maxValue;

        _value = MaxValue;
    }

    public float Ratio => (float)(_value - MinValue) / (MaxValue - MinValue);

    public bool IsAlive => _value > MinValue;

    public int Value => _value;

    public int Max => MaxValue;

    public bool TryTakeDamage(int damage)
    {
        if (damage < 0 || IsAlive == false)
        {
            return false;
        }

        _value = Math.Max(_value - damage, MinValue);
        Changed?.Invoke();

        if (_value == MinValue)
        {
            Died?.Invoke();
        }

        return true;
    }

    public bool Heal(int healValue)
    {
        if (healValue < 0 || IsAlive == false)
        {
            return false;
        }

        _value = Math.Min(_value + healValue, MaxValue);
        Changed?.Invoke();

        return true;
    }

    public int GetValue()
    {
        return _value;
    }
}