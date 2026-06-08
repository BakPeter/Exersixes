// See https://aka.ms/new-console-template for more information

using System.Text;

namespace Exercises.Exercises;

internal class ExcludeStrings
{
    internal static string Execute(
        string str,
        string exclude1,
        string exclude2)
    {
        if (string.IsNullOrEmpty(str))
        {
            return str;
        }

        if (!string.IsNullOrEmpty(exclude1))
        {
            str = str.Replace(exclude1, string.Empty);
        }

        if (!string.IsNullOrEmpty(exclude2))
        {
            str = str.Replace(exclude2, string.Empty);
        }

        return str;
    }

    // internal static string Execute(string str, string exclude1, string exclude2)
    // {
    //     //str = str.Replace(exclude1, string.Empty).Replace(exclude2, string.Empty);
    //     //Console.WriteLine(str);
    //
    //     var length = str.Length;
    //     var result = new char[length];
    //     var resultIndex = 0;
    //
    //     for (var i = 0; i < str.Length; i++)
    //     {
    //         var matchFound = false;
    //
    //         // Check if exclude1 matches at current position
    //         if (i + exclude1.Length <= str.Length)
    //         {
    //             var matches = true;
    //             for (var j = 0; j < exclude1.Length; j++)
    //             {
    //                 if (str[i + j] != exclude1[j])
    //                 {
    //                     matches = false;
    //                     break;
    //                 }
    //             }
    //             if (matches)
    //             {
    //                 i += exclude1.Length - 1; // Skip the matched substring
    //                 matchFound = true;
    //             }
    //         }
    //
    //         // Check if exclude2 matches a  t current position (if no match with exclude1)
    //         if (!matchFound && i + exclude2.Length <= str.Length)
    //         {
    //             var matches = true;
    //             for (var j = 0; j < exclude2.Length; j++)
    //             {
    //                 if (str[i + j] != exclude2[j])
    //                 {
    //                     matches = false;
    //                     break;
    //                 }
    //             }
    //             if (matches)
    //             {
    //                 i += exclude2.Length - 1; // Skip the matched substring
    //                 matchFound = true;
    //             }
    //         }
    //
    //         // If no match found, add current character to result
    //         if (!matchFound)
    //         {
    //             result[resultIndex++] = str[i];
    //         }
    //     }
    //
    //     return new string(result, 0, resultIndex);
    // }

    // private static string ExcludeInternal(string str, string exclude)
    // {
    //     var length = str.Length;
    //     var result = new char[length];
    //     var resultIndex = 0;
    //
    //     for (var i = 0; i < str.Length; i++)
    //     {
    //         var matchFound = false;
    //
    //         // Check if exclude matches at current position
    //         if (i + exclude.Length <= str.Length)
    //         {
    //             var matches = true;
    //             for (var j = 0; j < exclude.Length; j++)
    //             {
    //                 if (str[i + j] != exclude[j])
    //                 {
    //                     matches = false;
    //                     break;
    //                 }
    //             }
    //             if (matches)
    //             {
    //                 i += exclude.Length - 1; // Skip the matched substring
    //                 matchFound = true;
    //             }
    //         }
    //
    //         // If no match found, add current character to result
    //         if (!matchFound)
    //         {
    //             result[resultIndex++] = str[i];
    //         }
    //     }
    //
    //     return new string(result, 0, resultIndex);
    // }
}