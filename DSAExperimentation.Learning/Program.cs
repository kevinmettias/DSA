using System.Globalization;
using System.Text;

using DSAExperimentation.Learning;
using DSAExperimentation.Learning.Corpus.Grading;
using DSAExperimentation.Learning.Corpus.Sync;
using DSAExperimentation.Learning.Documentation;
using DSAExperimentation.Learning.Export;
using DSAExperimentation.Learning.Index;
using DSAExperimentation.Learning.Library;
using DSAExperimentation.Learning.Model;
using DSAExperimentation.Learning.Pages;
using DSAExperimentation.Learning.Specializations;

// The learning program (ARCHITECTURE 21.4, 21.7): the concept index's model, and the commands that
// write the index and the study views. `index` writes the derived relationship file (P1.2); `pages`
// writes a page for every concept and the families README (P1.5); `study` writes the concept-first
// paths, the blind practice lists with their keys, the progress summary and the study plan (P1.6);
// `next` prints what is due for review today, or on the day it is given, and what to study next;
// `grade` grades a file of answers to the exercises over the math problem corpus; `sync-corpus` asks
// LMFDB and the Manifold Page for that corpus and is the only command that uses the network; `export`
// writes the connected knowledge model JSON for Study Lab and KWS (§21.8); `library` writes what the library's types are
// built from and what can take their place, read from its code; `specialize` writes the library's types that are written out
// for one length, from the general form they are a case of. An unknown command is refused rather than silently ignored.
const int NoCommandExitCode = 2;
const int NotAllRightExitCode = 1;
const string IndexCommand = "index";
const string PagesCommand = "pages";
const string ProblemsCommand = "problems";
const string StudyCommand = "study";
const string NextCommand = "next";
const string SyncCorpusCommand = "sync-corpus";
const string GradeCommand = "grade";
const string ExportCommand = "export";
const string DocsCommand = "docs";
const string LibraryCommand = "library";
const string FieldCoverageCommand = "field-coverage";
const string SpecializeCommand = "specialize";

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

if (args is [LibraryCommand])
{
    var pages = LibraryPages.Render(Repository.Root());

    ConceptPages.Write(Repository.Root(), pages);
    Console.WriteLine($"Wrote {pages.Count} library pages to {LearningConstants.GeneratedFolder}.");
    return 0;
}

if (args is [SpecializeCommand])
{
    var sources = FixedTransformSources.Render();

    ConceptPages.Write(Repository.Root(), sources);
    Console.WriteLine($"Wrote {string.Join(", ", sources.Select(source => source.RelativePath))}.");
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

if (args is [NextCommand] or [NextCommand, _])
{
    var day = DateOnly.FromDateTime(DateTime.Now);

    if (args is [_, var text]
        && !DateOnly.TryParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out day))
    {
        Console.Error.WriteLine($"'{text}' is no date written as 2026-12-24.");
        return NoCommandExitCode;
    }

    Console.Write(NextPage.RenderFor(day, Repository.Root()));
    return 0;
}

if (args is [SyncCorpusCommand])
{
    using var client = new HttpClient();
    var sync = new CorpusSync(client, Task.Delay);

    foreach (var line in await sync.RunAsync(Repository.Root(), DateOnly.FromDateTime(DateTime.Now)))
    {
        Console.WriteLine($"Wrote {line}.");
    }

    return 0;
}

if (args is [GradeCommand, var file])
{
    if (!File.Exists(file))
    {
        Console.Error.WriteLine($"There is no file '{file}'.");
        return NoCommandExitCode;
    }

    try
    {
        CorpusGrade[] grades =
        [
            .. CorpusAnswer.Parse(File.ReadAllText(file)).Select(answer => CorpusGrader.Grade(CorpusExercises.Find(answer.Exercise), answer)),
        ];

        Console.Write(CorpusPage.Report(grades));
        return grades.All(grade => grade.Right == CorpusGrade.Parts) ? 0 : NotAllRightExitCode;
    }
    catch (FormatException fault)
    {
        Console.Error.WriteLine(fault.Message);
        return NoCommandExitCode;
    }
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
