namespace ValidationLab.Core.Exercise5;

public static class IsbnRules
{
    public static bool IsValidIsbn13(string? isbn)
    {
        if (string.IsNullOrWhiteSpace(isbn))
            return false;

        if (isbn.Length != 13)
            return false;

        if (!isbn.All(c => c >= '0' && c <= '9'))
            return false;

        if (!isbn.StartsWith("978") && !isbn.StartsWith("979"))
            return false;

        int sum = 0;

        for (int i = 0; i < 13; i++)
        {
            int digit = isbn[i] - '0';

            sum += digit * (i % 2 == 0 ? 1 : 3);
        }

        return sum % 10 == 0;
    }
}