using System.Collections.Frozen;
using System.Collections.Immutable;

namespace DSAExperimentation.Domain.Language.English.Inflection;

// The verbs whose past is not the regular -ed, a closed list: new verbs are all regular. Some are
// irregular in one variety alone, British "learnt" and American "snuck", or differ, "got" and "gotten", so
// each variety has a short list of its own beside the common one. A verb with one of these behind a prefix,
// "undergo" or "withstand", changes as it does and is listed too, since "behave" and "welcome" only look
// like such verbs.
/// <summary>English's irregular verbs by their principal parts, in each variety.</summary>
public static class IrregularVerbs
{
    private static readonly ImmutableArray<VerbParts> Common = PartsOf("""
        arise arose arisen|awake awoke awoken|babysit babysat babysat|be was been|bear bore borne|beat beat beaten
        become became become|begin began begun|bend bent bent|bet bet bet|bid bid bid|bind bound bound|bite bit bitten
        bleed bled bled|blow blew blown|break broke broken|breed bred bred|bring brought brought
        broadcast broadcast broadcast|build built built|burst burst burst|buy bought bought|cast cast cast
        catch caught caught|choose chose chosen|cling clung clung|come came come|cost cost cost|creep crept crept
        cut cut cut|deal dealt dealt|dig dug dug|do did done|draw drew drawn|drink drank drunk|drive drove driven
        eat ate eaten|fall fell fallen|feed fed fed|feel felt felt|fight fought fought|find found found|flee fled fled
        fling flung flung|fly flew flown|forbid forbade forbidden|forecast forecast forecast|foresee foresaw foreseen
        forget forgot forgotten|forgive forgave forgiven|forgo forwent forgone|freeze froze frozen|give gave given
        go went gone|grind ground ground|grow grew grown|hang hung hung|have had had|hear heard heard|hide hid hidden
        hit hit hit|hold held held|hurt hurt hurt|input input input|keep kept kept|kneel knelt knelt|know knew known
        lay laid laid|lead led led|leave left left|lend lent lent|let let let|lie lay lain|light lit lit|lose lost lost
        make made made|mean meant meant|meet met met|mislead misled misled|mistake mistook mistaken
        misunderstand misunderstood misunderstood|outdo outdid outdone|outgrow outgrew outgrown|outrun outran outrun
        overcome overcame overcome|overdo overdid overdone|overhear overheard overheard|override overrode overridden
        overrun overran overrun|overtake overtook overtaken|overthrow overthrew overthrown|partake partook partaken
        pay paid paid|put put put|quit quit quit|read read read|rebuild rebuilt rebuilt|redo redid redone
        repay repaid repaid|rerun reran rerun|reset reset reset|rewrite rewrote rewritten|ride rode ridden|rid rid rid
        ring rang rung|rise rose risen|run ran run|say said said|see saw seen|seek sought sought|sell sold sold
        send sent sent|set set set|sew sewed sewn|shake shook shaken|shed shed shed|shine shone shone|shoot shot shot
        show showed shown|shrink shrank shrunk|shut shut shut|sing sang sung|sink sank sunk|sit sat sat|slay slew slain
        sleep slept slept|slide slid slid|sling slung slung|slit slit slit|sow sowed sown|speak spoke spoken
        speed sped sped|spend spent spent|spin spun spun|split split split|spread spread spread|spring sprang sprung
        stand stood stood|steal stole stolen|stick stuck stuck|sting stung stung|stink stank stunk|stride strode stridden
        strike struck struck|string strung strung|strive strove striven|swear swore sworn|sweep swept swept
        swell swelled swollen|swim swam swum|swing swung swung|take took taken|teach taught taught|tear tore torn
        tell told told|think thought thought|throw threw thrown|thrust thrust thrust|tread trod trodden
        undergo underwent undergone|understand understood understood|undertake undertook undertaken|undo undid undone
        uphold upheld upheld|upset upset upset|wake woke woken|wear wore worn|weave wove woven|weep wept wept|win won won
        wind wound wound|withdraw withdrew withdrawn|withhold withheld withheld|withstand withstood withstood
        wring wrung wrung|write wrote written
        """);

    private static readonly ImmutableArray<VerbParts> British = PartsOf("""
        burn burnt burnt|dream dreamt dreamt|get got got|lean leant leant|leap leapt leapt|learn learnt learnt
        smell smelt smelt|spell spelt spelt|spill spilt spilt|spit spat spat|spoil spoilt spoilt
        """);

    private static readonly ImmutableArray<VerbParts> American = PartsOf("""
        dive dove dived|fit fit fit|get got gotten|sneak snuck snuck|spit spit spit
        """);

    private static readonly FrozenDictionary<(string Plain, EnglishVariety Variety), VerbParts> ByPlain =
        Enum.GetValues<EnglishVariety>()
            .SelectMany(variety => In(variety).Select(parts => (Variety: variety, Parts: parts)))
            .ToFrozenDictionary(entry => (entry.Parts.Plain, entry.Variety), entry => entry.Parts);

    /// <summary>Lists a variety's irregular verbs.</summary>
    /// <param name="variety">Whose verbs.</param>
    /// <returns>Their principal parts, those both varieties share first.</returns>
    public static ImmutableArray<VerbParts> In(EnglishVariety variety) =>
        [.. Common, .. variety == EnglishVariety.British ? British : American];

    /// <summary>Finds a verb's principal parts if it is irregular.</summary>
    /// <param name="verb">The verb's plain form, lowercase.</param>
    /// <param name="variety">In whose English.</param>
    /// <param name="parts">Its parts, when it is.</param>
    /// <returns>Whether it is irregular there.</returns>
    public static bool TryFind(string verb, EnglishVariety variety, out VerbParts parts) => ByPlain.TryGetValue((verb, variety), out parts);

    private static ImmutableArray<VerbParts> PartsOf(string table) =>
        [.. WordTable.EntriesOf(table).Select(words => new VerbParts(words[0], words[1], words[2]))];
}
