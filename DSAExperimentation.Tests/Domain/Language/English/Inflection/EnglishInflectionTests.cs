using DSAExperimentation.Domain.Language.English;
using DSAExperimentation.Domain.Language.English.Inflection;
using DSAExperimentation.Domain.Language.Grammar;

namespace DSAExperimentation.Tests.Domain.Language.English.Inflection;

// The forms as dictionaries print them, each line a rule or the words that go against it.
public sealed partial class EnglishNounsTests
{
    [Theory]
    [InlineData("cat boy key photo roof belief chief cow", "cats boys keys photos roofs beliefs chiefs cows")]
    [InlineData("bus box buzz dish church topaz waltz", "buses boxes buzzes dishes churches topazes waltzes")]
    [InlineData("quiz fez whiz", "quizzes fezzes whizzes")]
    [InlineData("stomach monarch loch", "stomachs monarchs lochs")]
    [InlineData("city fly soliloquy baby", "cities flies soliloquies babies")]
    [InlineData("hero potato tomato echo", "heroes potatoes tomatoes echoes")]
    [InlineData("man woman child tooth foot goose mouse ox person", "men women children teeth feet geese mice oxen people")]
    [InlineData("half knife leaf life shelf thief wolf", "halves knives leaves lives shelves thieves wolves")]
    [InlineData("sheep deer species series aircraft fish", "sheep deer species series aircraft fish")]
    [InlineData("analysis basis crisis paralysis hypothesis axis", "analyses bases crises paralyses hypotheses axes")]
    [InlineData("matrix vertex index criterion bacterium", "matrices vertices indexes criteria bacteria")]
    public void Plural_ANoun_IsTheDictionarys(string nouns, string plurals) =>
        Assert.Equal(plurals.Split(' '), nouns.Split(' ').Select(EnglishNouns.Plural));

    [Theory]
    [InlineData("grandchild policewoman fireman dormouse eyetooth", "grandchildren policewomen firemen dormice eyeteeth")]
    [InlineData("midwife penknife bookshelf werewolf meatloaf", "midwives penknives bookshelves werewolves meatloaves")]
    [InlineData("human german talisman mongoose crowfoot", "humans germans talismans mongooses crowfeet")]
    [InlineData("hovercraft handicraft craft salesperson box", "hovercraft handicrafts crafts salespeople boxes")]
    public void Plural_ACompound_IsItsLastWords(string nouns, string plurals) =>
        Assert.Equal(plurals.Split(' '), nouns.Split(' ').Select(EnglishNouns.Plural));

    [Fact]
    public void Plural_NoNoun_Throws() => Assert.Throws<ArgumentException>(() => EnglishNouns.Plural(""));
}

/// <summary>The verbs' forms, by rule and by table.</summary>
public sealed partial class EnglishVerbsTests
{
    [Theory]
    [InlineData("walk", "walks walked walking")]
    [InlineData("like", "likes liked liking")]
    [InlineData("agree", "agrees agreed agreeing")]
    [InlineData("die", "dies died dying")]
    [InlineData("dye", "dyes dyed dyeing")]
    [InlineData("singe", "singes singed singeing")]
    [InlineData("sue", "sues sued suing")]
    [InlineData("hoe", "hoes hoed hoeing")]
    [InlineData("try", "tries tried trying")]
    [InlineData("play", "plays played playing")]
    [InlineData("ski", "skis skied skiing")]
    [InlineData("pass", "passes passed passing")]
    [InlineData("panic", "panics panicked panicking")]
    [InlineData("sync", "syncs synced syncing")]
    [InlineData("stop", "stops stopped stopping")]
    [InlineData("fix", "fixes fixed fixing")]
    [InlineData("rain", "rains rained raining")]
    [InlineData("quiz", "quizzes quizzed quizzing")]
    [InlineData("open", "opens opened opening")]
    [InlineData("visit", "visits visited visiting")]
    [InlineData("prefer", "prefers preferred preferring")]
    [InlineData("offer", "offers offered offering")]
    [InlineData("control", "controls controlled controlling")]
    [InlineData("riot", "riots rioted rioting")]
    [InlineData("equip", "equips equipped equipping")]
    [InlineData("veto", "vetoes vetoed vetoing")]
    public void Forms_ARegularVerb_AreSpelledAlikeInBothVarieties(string verb, string forms)
    {
        foreach (var variety in Enum.GetValues<EnglishVariety>())
        {
            Assert.Equal<IEnumerable<string>>([verb, .. forms.Split(' ')], EnglishForms.Of(verb, WordClass.Verb, variety));
        }
    }

    [Theory]
    [InlineData("travel", "travelled travelling", "traveled traveling")]
    [InlineData("cancel", "cancelled cancelling", "canceled canceling")]
    [InlineData("fuel", "fuelled fuelling", "fueled fueling")]
    [InlineData("dial", "dialled dialling", "dialed dialing")]
    [InlineData("parallel", "paralleled paralleling", "paralleled paralleling")]
    [InlineData("compel", "compelled compelling", "compelled compelling")]
    [InlineData("fail", "failed failing", "failed failing")]
    [InlineData("learn", "learnt learning", "learned learning")]
    [InlineData("fit", "fitted fitting", "fit fitting")]
    public void PartsAndParticiple_InEachVariety_AreItsOwn(string verb, string british, string american)
    {
        Assert.Equal(british, PastAndIng(verb, EnglishVariety.British));
        Assert.Equal(american, PastAndIng(verb, EnglishVariety.American));

        static string PastAndIng(string verb, EnglishVariety variety) =>
            $"{EnglishVerbs.PartsOf(verb, variety).Past} {EnglishVerbs.PresentParticiple(verb, variety)}";
    }

    [Theory]
    [InlineData("be", "be am are is was were been being")]
    [InlineData("have", "have has had having")]
    [InlineData("do", "do does did done doing")]
    [InlineData("go", "go goes went gone going")]
    [InlineData("put", "put puts putting")]
    [InlineData("begin", "begin begins began begun beginning")]
    [InlineData("lie", "lie lies lay lain lying")]
    [InlineData("undergo", "undergo undergoes underwent undergone undergoing")]
    [InlineData("write", "write writes wrote written writing")]
    [InlineData("see", "see sees saw seen seeing")]
    public void Forms_AnIrregularVerb_AreItsOwn(string verb, string forms) =>
        Assert.Equal<IEnumerable<string>>(forms.Split(' '), EnglishForms.Of(verb, WordClass.Verb, EnglishVariety.British));

    [Fact]
    public void Finite_Be_AgreesWithEverySubject()
    {
        Assert.Equal("am are is are are are", Subjects(GrammaticalTense.Present));
        Assert.Equal("was were was were were were", Subjects(GrammaticalTense.Past));

        static string Subjects(GrammaticalTense tense) => string.Join(' ',
            from number in Enum.GetValues<GrammaticalNumber>()
            from person in Enum.GetValues<GrammaticalPerson>()
            select EnglishVerbs.Finite("be", tense, person, number, EnglishVariety.American));
    }

    [Fact]
    public void PartsOf_Get_KeepsTheOldParticipleInAmerica()
    {
        Assert.Equal(new VerbParts("get", "got", "got"), EnglishVerbs.PartsOf("get", EnglishVariety.British));
        Assert.Equal(new VerbParts("get", "got", "gotten"), EnglishVerbs.PartsOf("get", EnglishVariety.American));
    }

    // A verb that only looks like "have" or "come" with a prefix is regular.
    [Fact]
    public void PartsOf_AVerbThatOnlyLooksIrregular_IsRegular()
    {
        Assert.Equal("behaved", EnglishVerbs.PartsOf("behave", EnglishVariety.British).Past);
        Assert.Equal("welcomed", EnglishVerbs.PartsOf("welcome", EnglishVariety.British).Past);
    }

    [Fact]
    public void In_EachVariety_HasNoVerbTwiceAndNoRegularOne()
    {
        foreach (var variety in Enum.GetValues<EnglishVariety>())
        {
            var verbs = IrregularVerbs.In(variety);

            Assert.Equal(verbs.Length, verbs.Select(parts => parts.Plain).Distinct().Count());
            Assert.All(verbs, parts => Assert.NotEqual((SuffixSpelling.WithEd(parts.Plain, variety), SuffixSpelling.WithEd(parts.Plain, variety)), (parts.Past, parts.PastParticiple)));
        }
    }
}

/// <summary>The auxiliaries' negative forms.</summary>
public sealed partial class EnglishAuxiliariesTests
{
    [Theory]
    [InlineData("is", "isn't")]
    [InlineData("does", "doesn't")]
    [InlineData("would", "wouldn't")]
    [InlineData("will", "won't")]
    [InlineData("shall", "shan't")]
    [InlineData("can", "can't")]
    public void TryNegate_AnAuxiliary_TakesTheEnding(string form, string negative)
    {
        Assert.True(EnglishAuxiliaries.TryNegate(form, out var found));
        Assert.Equal(negative, found);
    }

    [Theory]
    [InlineData("am")]
    [InlineData("may")]
    [InlineData("goes")]
    public void TryNegate_AmAndFullVerbs_HaveNone(string form) => Assert.False(EnglishAuxiliaries.TryNegate(form, out _));

    [Fact]
    public void Modals_AllButMay_HaveANegative()
    {
        Assert.Equal(["may"], EnglishAuxiliaries.Modals.Select(modal => modal.Present).Where(form => !EnglishAuxiliaries.TryNegate(form, out _)));
        Assert.Equal(["could", "might", "should", "would", "", ""], EnglishAuxiliaries.Modals.Select(modal => modal.Past));
    }
}

/// <summary>The degrees of comparison, by the ending and by "more".</summary>
public sealed partial class EnglishComparisonTests
{
    [Theory]
    [InlineData("tall", "taller", "tallest")]
    [InlineData("nice", "nicer", "nicest")]
    [InlineData("free", "freer", "freest")]
    [InlineData("big", "bigger", "biggest")]
    [InlineData("new", "newer", "newest")]
    [InlineData("happy", "happier", "happiest")]
    [InlineData("dry", "drier", "driest")]
    [InlineData("shy", "shyer", "shyest")]
    [InlineData("grey", "greyer", "greyest")]
    [InlineData("simple", "simpler", "simplest")]
    [InlineData("narrow", "narrower", "narrowest")]
    [InlineData("clever", "cleverer", "cleverest")]
    [InlineData("quiet", "quieter", "quietest")]
    [InlineData("early", "earlier", "earliest")]
    [InlineData("soon", "sooner", "soonest")]
    [InlineData("good", "better", "best")]
    [InlineData("far", "further", "furthest")]
    [InlineData("quickly", "more quickly", "most quickly")]
    [InlineData("polite", "more polite", "most polite")]
    [InlineData("ordinary", "more ordinary", "most ordinary")]
    [InlineData("beautiful", "more beautiful", "most beautiful")]
    [InlineData("tired", "more tired", "most tired")]
    [InlineData("real", "more real", "most real")]
    public void At_EachDegree_IsTheDictionarys(string word, string comparative, string superlative)
    {
        Assert.Equal<IEnumerable<string>>([word, comparative, superlative], EnglishForms.Of(word, WordClass.Adjective, EnglishVariety.British));
        Assert.Equal<IEnumerable<string>>([word, comparative, superlative], EnglishForms.Of(word, WordClass.Adverb, EnglishVariety.American));
    }

    [Fact]
    public void At_Cruel_DoublesInBritain()
    {
        Assert.Equal("crueller", EnglishComparison.At("cruel", ComparisonDegree.Comparative, EnglishVariety.British));
        Assert.Equal("crueler", EnglishComparison.At("cruel", ComparisonDegree.Comparative, EnglishVariety.American));
    }
}
