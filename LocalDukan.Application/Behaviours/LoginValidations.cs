using System.Text.RegularExpressions;

namespace LocalDukan.Application.Behaviours
{
    public static class LoginValidations
    {
        // Accepts:
        // - international numbers (E.164-like, + and 7–15 digits),
        // - common local formats with separators (spaces, dashes, dots, parentheses),
        // - username (alphanumeric with . _ - separators),
        // - email addresses.
        public static readonly Regex LoginIdentifier = new Regex(
            @"^(?:(?:\+?\d{7,15})|(?:\+?\d{1,3}[-.\s]?\(?\d{1,4}\)?[-.\s]?\d{1,4}[-.\s]?\d{1,9})|(?:[a-zA-Z0-9]+(?:[._-][a-zA-Z0-9]+)*)|(?:[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}))$",
            RegexOptions.Compiled | RegexOptions.CultureInvariant);
    }
}