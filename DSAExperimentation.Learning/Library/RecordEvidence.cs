using DSAExperimentation.Learning.Evidence;
using DSAExperimentation.Learning.Index;
using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Library;

// What the code, the tests and the kept times say about one specialization record, each on its own. That two versions share
// a part does not say that one is a case of the other, that they agree does not say either, and that one is faster has to be
// measured. So a record that has one kind of evidence is not counted as having another.
internal sealed record RecordEvidence(
    SpecializationRecord Record,
    DerivationPage.Link Link,
    IReadOnlyList<Substitution> Chosen,
    IReadOnlyList<string> Tests,
    EvidenceClassReport Times)
{
    // One version uses the code of the other side, and is not only like it.
    public bool IsBuiltFromTheOther => IsAWay(Link);

    // On the way to the other side a part is chosen that was left open.
    public bool ChoosesAPart => Chosen.Count > 0;

    public bool IsRunBesideAnother => Tests.Count > 0;

    public bool HasTimes => Times.BaselineRows.Count > 0 || Times.ArchitectureSections.Count > 0;

    public static IReadOnlyList<RecordEvidence> Read(
        LibraryMap map, TestReach tests, IReadOnlyList<SpecializationRecord> records, BaselineMeasurements times) =>
        [.. records.Select(record => Of(map, tests, record, times))];

    // On the side that is built from the other: each version that is, beside each that is not.
    public static IReadOnlyList<(Type Derived, Type Dedicated)> DerivedAndDedicated(LibraryMap map, SpecializationRecord record)
    {
        var (general, special) = (LibraryTypes(record.FromImplementations), LibraryTypes(record.ToImplementations));

        return DerivationPage.LinkOf(map, record).Kind switch
        {
            DerivationPage.LinkKind.SpecialUsesGeneral => Pairs(map, special, general),
            DerivationPage.LinkKind.GeneralUsesSpecial => Pairs(map, general, special),
            _ => [],
        };
    }

    // A strategy is a method of a judged solution. No record names one so far, and the library's map does not hold them.
    public static List<Type> LibraryTypes(IReadOnlyList<RelationshipEnd> ends) =>
        [.. ends.Where(end => end.Kind == RelationshipEndKind.LibraryType).Select(end => end.Type)];

    private static bool IsAWay(DerivationPage.Link link) =>
        link.Kind is DerivationPage.LinkKind.SpecialUsesGeneral or DerivationPage.LinkKind.GeneralUsesSpecial;

    private static RecordEvidence Of(LibraryMap map, TestReach tests, SpecializationRecord record, BaselineMeasurements times)
    {
        var link = DerivationPage.LinkOf(map, record);
        var steps = IsAWay(link) ? link.Types.Zip(link.Types.Skip(1)) : [];
        var chosen = steps.SelectMany(step => map.Of(step.First).Given.Where(given => LibraryMap.OutermostDefinition(given.GeneralType) == step.Second)).ToList();
        var across = LibraryTypes(record.FromImplementations).SelectMany(_ => LibraryTypes(record.ToImplementations), (general, special) => (general, special));
        var together = DerivedAndDedicated(map, record).Concat(across).SelectMany(pair => tests.Together(pair.Item1, pair.Item2)).Distinct().ToList();

        return new(record, link, chosen, together, EvidenceModel.ReportOf(record.Evidence, times));
    }

    private static List<(Type Derived, Type Dedicated)> Pairs(LibraryMap map, List<Type> side, List<Type> other)
    {
        var derived = side.Where(type => other.Exists(part => Derivation.Way(map, type, part) is not null)).ToList();

        return [.. derived.SelectMany(_ => side.Except(derived), (built, dedicated) => (built, dedicated))];
    }
}
