using System.Text;

namespace DSAExperimentation.Learning.Model;

// The one spelling of a family's file name element (ARCHITECTURE 21.7, P1.6): its ConceptFamily name
// in kebab-case. The family records under Families, their authored Markdown and every generated study
// page take their name element from here, so a page and the definition it renders cannot drift apart.
internal static class FamilyNames
{
    internal static string KebabCase(ConceptFamily family)
    {
        var name = family.ToString();
        var text = new StringBuilder(name.Length);

        for (var index = 0; index < name.Length; index++)
        {
            if (char.IsUpper(name[index]))
            {
                if (index > 0)
                {
                    text.Append('-');
                }

                text.Append(char.ToLowerInvariant(name[index]));
            }
            else
            {
                text.Append(name[index]);
            }
        }

        return text.ToString();
    }
}
