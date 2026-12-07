namespace DSAExperimentation.Domain.Computing.Paths;

// Java package names: identifiers joined by '.', the root written first, so "com.example.app" names app
// inside example inside com. A domain name reversed, as the Java Language Specification asks a
// package's name to begin: the same tree of names DomainNames walks, written root first, so NamePath's
// rule serves it as it serves folder paths: "com.example.app" lies inside "com.example", and
// "com.examples" does not.
/// <summary>The notation Java package names are written in: '.' between identifiers, the root first.</summary>
public readonly struct JavaPackageNames : IPathNotation
{
    /// <summary>The character between two identifiers in a package name.</summary>
    public const char Separator = '.';

    static char IPathNotation.Separator => Separator;

    /// <inheritdoc/>
    public static bool IsRootFirst => true;
}
