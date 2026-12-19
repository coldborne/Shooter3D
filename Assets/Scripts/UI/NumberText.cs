using System.Globalization;

public static class NumberText
{
    private const string GroupedFormat = "#,0";
    private const string GroupSeparator = " ";

    private static readonly NumberFormatInfo GroupedNumbers = new NumberFormatInfo { NumberGroupSeparator = GroupSeparator };

    public static string Group(int value)
    {
        return value.ToString(GroupedFormat, GroupedNumbers);
    }
}
