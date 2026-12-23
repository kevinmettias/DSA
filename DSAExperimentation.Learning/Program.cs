using System.Text;

using DSAExperimentation.Learning;
using DSAExperimentation.Learning.Documentation;
using DSAExperimentation.Learning.Export;
using DSAExperimentation.Learning.Index;
using DSAExperimentation.Learning.Model;
using DSAExperimentation.Learning.Pages;

// The learning program (ARCHITECTURE 21.4, 21.7): the concept index's model, and the commands that
// write the index and the study views. `index` writes the derived relationship file (P1.2); `pages`
// writes a page for every concept and the families README (P1.5); `study` writes the concept-first
// paths, the blind practice lists with their keys, and the progress summary (P1.6); `export` writes
// the connected knowledge model JSON for Study Lab and KWS (§21.8). An unknown command is refused
// rather than silently ignored.
const int NoCommandExitCode = 2;
const string IndexCommand = "index";
const string PagesCommand = "pages";
const string ProblemsCommand = "problems";
const string StudyCommand = "study";
const string ExportCommand = "export";
const string DocsCommand = "docs";
const string FieldCoverageCommand = "field-coverage";

if (args is [IndexCommand])
{
    var rows = GeneratedIndex.Rows();
    var path = GeneratedIndex.PathIn(Repository.Root());
    var directory = Path.GetDirectoryName(path)
        ?? throw new InvalidOperationException($"The generated index path {path} names no directory.");

    Directory.CreateDirectory(directory);
    File.WriteAllText(path, GeneratedIndex.Render(rows), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));

    var strategiesWithReach = rows
        .Where(row => row.Kind == RelationshipKind.Uses)
        .Select(row => row.From)
        .Distinct(StringComparer.Ordinal)
        .Count();

    Console.WriteLine($"Wrote {rows.Count} relationships to {GeneratedIndex.RelativePath}, {strategiesWithReach} strategies among them.");

    foreach (var group in rows.GroupBy(row => (row.KindText, row.Evidence)).OrderBy(group => group.Key.KindText, StringComparer.Ordinal).ThenBy(group => group.Key.Evidence))
    {
        Console.WriteLine($"  {group.Key.KindText} / {group.Key.Evidence}: {group.Count()}");
    }

    return 0;
}

if (args is [PagesCommand])
{
    var pages = ConceptPages.Render();

    ConceptPages.Write(Repository.Root(), pages);

    Console.WriteLine($"Wrote {pages.Count} concept pages to {LearningConstants.GeneratedFolder}.");

    foreach (var page in pages)
    {
        Console.WriteLine($"  {page.RelativePath}");
    }

    return 0;
}

if (args is [ProblemsCommand])
{
    var pages = ProblemPages.Render();

    ProblemPages.Write(Repository.Root(), pages);

    Console.WriteLine($"Wrote {pages.Count} problem pages to {LearningConstants.GeneratedFolder}.");

    foreach (var page in pages)
    {
        Console.WriteLine($"  {page.RelativePath}");
    }

    return 0;
}

if (args is [StudyCommand])
{
    var pages = StudyPages.Render();

    StudyPages.Write(Repository.Root(), pages);

    Console.WriteLine($"Wrote {pages.Count} study pages to {StudyPages.StudyDirectory}.");

    foreach (var page in pages)
    {
        Console.WriteLine($"  {page.RelativePath}");
    }

    return 0;
}

if (args is [ExportCommand])
{
    KnowledgeExport.Write(Repository.Root());
    Console.WriteLine($"Wrote the connected knowledge model to {KnowledgeExport.RelativePath}.");
    return 0;
}

if (args is [DocsCommand])
{
    ReferenceDocuments.Write(Repository.Root());
    Console.WriteLine(
        $"Wrote {ReferenceDocuments.DocumentsFile}, {ReferenceDocuments.DocumentationIndexFile}, "
        + $"{ReferenceDocuments.ArchitectureReferenceFile} and {ReferenceDocuments.WorklistReferenceFile}.");
    return 0;
}

if (args is [FieldCoverageCommand])
{
    return FieldCoverageReport.Write(Repository.Root());
}

if (args.Length > 0)
{
    Console.Error.WriteLine($"Unknown command '{args[0]}'.");
    return NoCommandExitCode;
}

return 0;
