using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Concepts;

// Bounded integer arithmetic: one of the direct computations recorded beside the core concept families.
internal sealed record BoundedIntegerArithmetic : Concept
{
    public override string Title => "Bounded integer arithmetic";

    public override IReadOnlyList<ConceptFamily> Families => [ConceptFamily.NumericAndRandomizedComputation];

    public static Variation AdjacentPrimeGapScan { get; } = new()
    {
        Concept = typeof(BoundedIntegerArithmetic),
        Title = "Adjacent prime gap scan",
        Change = "primes in the range are listed by a sieve and consecutive pairs are compared to find the smallest gap",
    };

    public static Variation BoundedSplitCounting { get; } = new()
    {
        Concept = typeof(BoundedIntegerArithmetic),
        Title = "Bounded split counting",
        Change = "ways to split candies among three children with a per-child cap are counted by enumeration or inclusion-exclusion over the bounded sum",
    };

    public static Variation BracketProgressiveTaxSum { get; } = new()
    {
        Concept = typeof(BoundedIntegerArithmetic),
        Title = "Bracket progressive tax sum",
        Change = "income is walked bracket by bracket, taxing each slice up to the next upper bound at its marginal rate",
    };

    public static Variation ClosestFactorPairSearch { get; } = new()
    {
        Concept = typeof(BoundedIntegerArithmetic),
        Title = "Closest factor-pair search",
        Change = "candidate divisors near the square root are scanned for both num+1 and num+2 to find the closest product pair",
    };

    public static Variation CommonFactorEnumeration { get; } = new()
    {
        Concept = typeof(BoundedIntegerArithmetic),
        Title = "Common-factor enumeration",
        Change = "candidates dividing the first value are tested against the second value, counting those that divide both",
    };

    public static Variation CoprimePairEnumeration { get; } = new()
    {
        Concept = typeof(BoundedIntegerArithmetic),
        Title = "Coprime pair enumeration",
        Change = "pairs of bounded values are enumerated and kept when their greatest common divisor is one",
    };

    public static Variation CyclicCutSymmetryCount { get; } = new()
    {
        Concept = typeof(BoundedIntegerArithmetic),
        Title = "Cyclic-cut symmetry count",
        Change = "cuts across a circular cake are counted with even-slice symmetry halving the number of distinct symmetric divisions",
    };

    public static Variation DigitPositionCounting { get; } = new()
    {
        Concept = typeof(BoundedIntegerArithmetic),
        Title = "Digit-position counting",
        Change = "each decimal place's contribution to the count of digit one is computed from higher and lower parts with boundary corrections",
    };

    public static Variation DigitTripleEnumeration { get; } = new()
    {
        Concept = typeof(BoundedIntegerArithmetic),
        Title = "Digit triple enumeration",
        Change = "three digit positions are chosen from the available digits, deduplicated in a set, and filtered for three-digit even values",
    };

    public static Variation DivisorPairEnumeration { get; } = new()
    {
        Concept = typeof(BoundedIntegerArithmetic),
        Title = "Divisor pair enumeration",
        Change = "each value's divisor pairs are enumerated up to its square root to count divisors and add them when the count is four",
    };

    public static Variation ExponentialCoverageCheck { get; } = new()
    {
        Concept = typeof(BoundedIntegerArithmetic),
        Title = "Exponential coverage check",
        Change = "each round multiplies the test capacity by the number of outcomes per pig, and the smallest count covering all buckets is found",
    };

    public static Variation FactorEnumeration { get; } = new()
    {
        Concept = typeof(BoundedIntegerArithmetic),
        Title = "Factor enumeration",
        Change = "candidates from one upward are tested as divisors and the requested rank-th divisor is returned as a factor",
    };

    public static Variation FirstLastPredicateSpan { get; } = new()
    {
        Concept = typeof(BoundedIntegerArithmetic),
        Title = "First-last predicate span",
        Change = "a scan records the first and last positions satisfying a predicate and returns the span between them",
    };

    public static Variation PalindromePrimeSearch { get; } = new()
    {
        Concept = typeof(BoundedIntegerArithmetic),
        Title = "Palindrome-prime search",
        Change = "candidates are scanned or generated as palindromes until one is verified prime above the lower bound",
    };

    public static Variation ReflectionDivisibilityCheck { get; } = new()
    {
        Concept = typeof(BoundedIntegerArithmetic),
        Title = "Reflection divisibility check",
        Change = "the corner reached by the reflected ray is determined by the greatest common divisor of the room dimensions and the reduced parities",
    };

    public static Variation ReverseSubtractionReachability { get; } = new()
    {
        Concept = typeof(BoundedIntegerArithmetic),
        Title = "Reverse-subtraction reachability",
        Change = "the target coordinates are reduced backward by subtracting the smaller from the larger until reaching the start pair or overshooting",
    };

    public static Variation SieveMarkingScan { get; } = new()
    {
        Concept = typeof(BoundedIntegerArithmetic),
        Title = "Sieve marking scan",
        Change = "once a prime candidate is found, its multiples are marked composite so later candidates skip marked entries",
    };

    public static Variation TimedCycleLookup { get; } = new()
    {
        Concept = typeof(BoundedIntegerArithmetic),
        Title = "Timed-cycle lookup",
        Change = "a periodic timer maps to a signal color by reducing within the repeating cycle and testing range boundaries",
    };

    public static Variation XorBasisMaxPartition { get; } = new()
    {
        Concept = typeof(BoundedIntegerArithmetic),
        Title = "XOR-basis partition maximum",
        Change = "the linear XOR basis over the array values and their sum determine the maximum partition value",
    };

    public static Variation BaseDivisionPredicate { get; } = new()
    {
        Concept = typeof(BoundedIntegerArithmetic),
        Title = "Base-division predicate",
        Change = "repeatedly dividing by the base until a remainder or the value one decides whether the value is a power of that base",
    };

    // A right-to-left bit scan propagates carry across runs of ones, counting each digit's
    // contribution to the total number of halving and increment steps.
    public static Variation BinaryCarryScan { get; } = new()
    {
        Concept = typeof(BoundedIntegerArithmetic),
        Title = "Binary carry scan",
        Change = "a right-to-left bit scan carries across runs of ones, accumulating each digit's contribution to the step count",
    };

    public static Variation BinaryDigitAccumulation { get; } = new()
    {
        Concept = typeof(BoundedIntegerArithmetic),
        Title = "Binary digit accumulation",
        Change = "digits are folded left to right with result = result × 2 + digit, converting a bit sequence into its numeric value",
    };

    public static Variation BinomialReductionProjection { get; } = new()
    {
        Concept = typeof(BoundedIntegerArithmetic),
        Title = "Binomial reduction projection",
        Change = "repeated adjacent sums project the string onto a linear combination of its original digits weighted by binomial coefficients",
    };

    public static Variation BitCountPrimeLookup { get; } = new()
    {
        Concept = typeof(BoundedIntegerArithmetic),
        Title = "Bit-count prime lookup",
        Change = "each integer's set-bit count is looked up in a precomputed set of prime populations to decide whether it qualifies",
    };

    public static Variation BitMaskCountingScan { get; } = new()
    {
        Concept = typeof(BoundedIntegerArithmetic),
        Title = "Bit-mask counting scan",
        Change = "each bit position is inspected by shift-and-mask or cleared together with its lowest set bit, accumulating the count of set bits",
    };

    public static Variation BitModuloCounter { get; } = new()
    {
        Concept = typeof(BoundedIntegerArithmetic),
        Title = "Bit modulo counter",
        Change = "each bit position is counted across all values modulo the required multiplicity and its residue reconstructs the unique value",
    };

    public static Variation BitPatternPowerCheck { get; } = new()
    {
        Concept = typeof(BoundedIntegerArithmetic),
        Title = "Bit-pattern power check",
        Change = "a bitwise pattern check decides whether a positive value has exactly one set bit, identifying powers of two",
    };

    public static Variation BitReversalShift { get; } = new()
    {
        Concept = typeof(BoundedIntegerArithmetic),
        Title = "Bit reversal shift",
        Change = "bits are consumed from the low end and shifted into a result so their order within the fixed word width is reversed",
    };

    // Two integers are added by XOR-ing carry-less bits while shifting the bitwise AND
    // carry left and folding it back in until no carry remains.
    public static Variation BitwiseCarryLoop { get; } = new()
    {
        Concept = typeof(BoundedIntegerArithmetic),
        Title = "Bitwise carry loop",
        Change = "bitwise XOR gives the carry-less sum while shifted AND carries are folded back in repeated steps until the carry vanishes",
    };

    // Digits are consumed from least significant to most significant with a running carry,
    // emitting each place value's result digit and forwarding the remaining carry.
    public static Variation DigitCarryAddition { get; } = new()
    {
        Concept = typeof(BoundedIntegerArithmetic),
        Title = "Digit carry addition",
        Change = "digits are processed from least significant to most significant with a running carry, emitting result digits and forwarding any remaining carry",
    };

    public static Variation DigitReversalAccumulation { get; } = new()
    {
        Concept = typeof(BoundedIntegerArithmetic),
        Title = "Digit reversal accumulation",
        Change = "digits are peeled from the low end and accumulated into a reversed result with overflow checks at each step",
    };

    public static Variation DigitalRootReduction { get; } = new()
    {
        Concept = typeof(BoundedIntegerArithmetic),
        Title = "Digital-root reduction",
        Change = "repeatedly summing decimal digits collapses a number to its single-digit digital root",
    };

    public static Variation RunningGcdAccumulation { get; } = new()
    {
        Concept = typeof(BoundedIntegerArithmetic),
        Title = "Running GCD accumulation",
        Change = "a running greatest common divisor is combined with each array value until the overall divisor stabilizes",
    };

    public static Variation ColumnDigitProduct { get; } = new()
    {
        Concept = typeof(BoundedIntegerArithmetic),
        Title = "Column digit product",
        Change = "decimal digits of two number strings are multiplied column by column and the carries are propagated into the result string",
    };

    // Every word collapses to a 26-bit letter-presence mask stored in a hash table with its
    // longest length, so disjoint pairs are found by one bitwise AND over mask keys.
    public static Variation LetterSetMaskIndex { get; } = new()
    {
        Concept = typeof(BoundedIntegerArithmetic),
        Title = "Letter-set mask index",
        Change = "words collapse into 26-bit letter-presence masks in a hash table keeping the longest word per mask, and disjoint pairs are tested by bitwise AND",
    };

    // Each word's character frequencies determine its multinomial permutation count
    // n! / product(count!), multiplied across words modulo the modulus.
    public static Variation MultinomialFrequencySignature { get; } = new()
    {
        Concept = typeof(BoundedIntegerArithmetic),
        Title = "Multinomial frequency signature",
        Change = "a word's character frequencies determine its distinct-permutation count n! / product(count!), multiplied across words modulo the modulus",
    };

    public static Variation ShortScaleWordComposition { get; } = new()
    {
        Concept = typeof(BoundedIntegerArithmetic),
        Title = "Short-scale word composition",
        Change = "a number is decomposed into short-scale chunks that are recursively rendered as words and joined with scale names",
    };
}
