RemovePunctuation not added to Text.Core: not used and rudimentary.

```cs
/// <summary>
/// Removes all punctuation characters from a given text,
/// leaving only the other characters, like letters and numbers.
/// </summary>
public struct _removepunctuation;

    /// <inheritdoc cref="_removepunctuation" />
    public static string RemovePunctuation  (this string?  input) => StringHelperCore.RemovePunctuation(input);

    /// <inheritdoc cref="_removepunctuation" />
    public static string RemovePunctuation(string? input)
    {
        if (input == null) 
            return "";

        var outChars = new char[input.Length];

        int j = 0;
        for (int i = 0; i < input.Length; i++)
        {
            char chr = input[i];

            if (char.IsPunctuation(chr))
                continue;

            outChars[j] = chr;
            j++;
        }

        return new string(outChars, 0, j);
    }
```