using System.Text;

using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Index;

// How a relationship kind is written in the generated file: ARCHITECTURE 21.4 spells the thirteen kinds
// as lowercase words ("reduces to", "benchmarked against"), and the enum's own member names differ
// only in their capitalisation, so the file's column is derived from the one list of kinds rather
// than kept as a second table that could drift.
internal static class RelationshipKindText
{
    internal static string Of(RelationshipKind kind)
    {
        var name = kind.ToString();
        var words = new StringBuilder(name.Length);

        for (var index = 0; index < name.Length; index++)
        {
            var letter = name[index];

            if (char.IsUpper(letter))
            {
                if (words.Length > 0)
                {
                    words.Append(' ');
                }

                words.Append(char.ToLowerInvariant(letter));
                continue;
            }

            words.Append(letter);
        }

        return words.ToString();
    }
}
