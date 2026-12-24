namespace DSAExperimentation.Domain.Science.Chemistry;

// Kept as the distance from hydrogen's, so that the default value of the type is hydrogen's number and every value there can
// be names an element.
/// <summary>An atomic number: an integer in the inclusive range 1..118; 1 by default.</summary>
public readonly struct AtomicNumber : IEquatable<AtomicNumber>, IComparable<AtomicNumber>
{
    /// <summary>The smallest atomic number (hydrogen).</summary>
    public const int Min = 1;

    /// <summary>The largest atomic number (oganesson).</summary>
    public const int Max = 118;

    private readonly int _aboveMin;

    /// <summary>Creates an atomic number, refusing anything outside 1..118.</summary>
    /// <param name="value">The atomic number Z.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="value"/> is outside 1..118.</exception>
    public AtomicNumber(int value)
    {
        if (value is < Min or > Max)
        {
            throw new ArgumentOutOfRangeException(nameof(value), value, $"An atomic number is {Min}..{Max}.");
        }

        _aboveMin = value - Min;
    }

    /// <summary>The atomic number Z.</summary>
    public int Value => _aboveMin + Min;

    /// <summary>Tries to make an atomic number, returning false when the value is outside 1..118.</summary>
    /// <param name="value">The candidate atomic number.</param>
    /// <param name="result">The atomic number when the value is in range.</param>
    /// <returns>True when the value is a valid atomic number.</returns>
    public static bool TryFrom(int value, out AtomicNumber result)
    {
        if (value is >= Min and <= Max)
        {
            result = new AtomicNumber(value);
            return true;
        }

        result = default;
        return false;
    }

    /// <inheritdoc />
    public bool Equals(AtomicNumber other) => _aboveMin == other._aboveMin;

    /// <inheritdoc />
    public override bool Equals(object? obj) => obj is AtomicNumber other && Equals(other);

    /// <inheritdoc />
    public override int GetHashCode() => Value;

    /// <inheritdoc />
    public int CompareTo(AtomicNumber other) => _aboveMin.CompareTo(other._aboveMin);

    /// <inheritdoc />
    public override string ToString() => Value.ToString();

    public static bool operator ==(AtomicNumber left, AtomicNumber right) => left.Equals(right);

    public static bool operator !=(AtomicNumber left, AtomicNumber right) => !left.Equals(right);
}

/// <summary>One chemical element's identity: atomic number, symbol and name.</summary>
/// <param name="AtomicNumber">The atomic number Z.</param>
/// <param name="Symbol">The element symbol.</param>
/// <param name="Name">The element name.</param>
public sealed record ChemicalElement(AtomicNumber AtomicNumber, string Symbol, string Name);

/// <summary>The periodic-table identity facts for all 118 elements.</summary>
public static class ChemicalElements
{
    private static readonly ChemicalElement[] Table =
    [
        Element(1, "H", "Hydrogen"), Element(2, "He", "Helium"), Element(3, "Li", "Lithium"), Element(4, "Be", "Beryllium"),
        Element(5, "B", "Boron"), Element(6, "C", "Carbon"), Element(7, "N", "Nitrogen"), Element(8, "O", "Oxygen"),
        Element(9, "F", "Fluorine"), Element(10, "Ne", "Neon"), Element(11, "Na", "Sodium"), Element(12, "Mg", "Magnesium"),
        Element(13, "Al", "Aluminium"), Element(14, "Si", "Silicon"), Element(15, "P", "Phosphorus"), Element(16, "S", "Sulfur"),
        Element(17, "Cl", "Chlorine"), Element(18, "Ar", "Argon"), Element(19, "K", "Potassium"), Element(20, "Ca", "Calcium"),
        Element(21, "Sc", "Scandium"), Element(22, "Ti", "Titanium"), Element(23, "V", "Vanadium"), Element(24, "Cr", "Chromium"),
        Element(25, "Mn", "Manganese"), Element(26, "Fe", "Iron"), Element(27, "Co", "Cobalt"), Element(28, "Ni", "Nickel"),
        Element(29, "Cu", "Copper"), Element(30, "Zn", "Zinc"), Element(31, "Ga", "Gallium"), Element(32, "Ge", "Germanium"),
        Element(33, "As", "Arsenic"), Element(34, "Se", "Selenium"), Element(35, "Br", "Bromine"), Element(36, "Kr", "Krypton"),
        Element(37, "Rb", "Rubidium"), Element(38, "Sr", "Strontium"), Element(39, "Y", "Yttrium"), Element(40, "Zr", "Zirconium"),
        Element(41, "Nb", "Niobium"), Element(42, "Mo", "Molybdenum"), Element(43, "Tc", "Technetium"), Element(44, "Ru", "Ruthenium"),
        Element(45, "Rh", "Rhodium"), Element(46, "Pd", "Palladium"), Element(47, "Ag", "Silver"), Element(48, "Cd", "Cadmium"),
        Element(49, "In", "Indium"), Element(50, "Sn", "Tin"), Element(51, "Sb", "Antimony"), Element(52, "Te", "Tellurium"),
        Element(53, "I", "Iodine"), Element(54, "Xe", "Xenon"), Element(55, "Cs", "Caesium"), Element(56, "Ba", "Barium"),
        Element(57, "La", "Lanthanum"), Element(58, "Ce", "Cerium"), Element(59, "Pr", "Praseodymium"), Element(60, "Nd", "Neodymium"),
        Element(61, "Pm", "Promethium"), Element(62, "Sm", "Samarium"), Element(63, "Eu", "Europium"), Element(64, "Gd", "Gadolinium"),
        Element(65, "Tb", "Terbium"), Element(66, "Dy", "Dysprosium"), Element(67, "Ho", "Holmium"), Element(68, "Er", "Erbium"),
        Element(69, "Tm", "Thulium"), Element(70, "Yb", "Ytterbium"), Element(71, "Lu", "Lutetium"), Element(72, "Hf", "Hafnium"),
        Element(73, "Ta", "Tantalum"), Element(74, "W", "Tungsten"), Element(75, "Re", "Rhenium"), Element(76, "Os", "Osmium"),
        Element(77, "Ir", "Iridium"), Element(78, "Pt", "Platinum"), Element(79, "Au", "Gold"), Element(80, "Hg", "Mercury"),
        Element(81, "Tl", "Thallium"), Element(82, "Pb", "Lead"), Element(83, "Bi", "Bismuth"), Element(84, "Po", "Polonium"),
        Element(85, "At", "Astatine"), Element(86, "Rn", "Radon"), Element(87, "Fr", "Francium"), Element(88, "Ra", "Radium"),
        Element(89, "Ac", "Actinium"), Element(90, "Th", "Thorium"), Element(91, "Pa", "Protactinium"), Element(92, "U", "Uranium"),
        Element(93, "Np", "Neptunium"), Element(94, "Pu", "Plutonium"), Element(95, "Am", "Americium"), Element(96, "Cm", "Curium"),
        Element(97, "Bk", "Berkelium"), Element(98, "Cf", "Californium"), Element(99, "Es", "Einsteinium"), Element(100, "Fm", "Fermium"),
        Element(101, "Md", "Mendelevium"), Element(102, "No", "Nobelium"), Element(103, "Lr", "Lawrencium"), Element(104, "Rf", "Rutherfordium"),
        Element(105, "Db", "Dubnium"), Element(106, "Sg", "Seaborgium"), Element(107, "Bh", "Bohrium"), Element(108, "Hs", "Hassium"),
        Element(109, "Mt", "Meitnerium"), Element(110, "Ds", "Darmstadtium"), Element(111, "Rg", "Roentgenium"), Element(112, "Cn", "Copernicium"),
        Element(113, "Nh", "Nihonium"), Element(114, "Fl", "Flerovium"), Element(115, "Mc", "Moscovium"), Element(116, "Lv", "Livermorium"),
        Element(117, "Ts", "Tennessine"), Element(118, "Og", "Oganesson"),
    ];

    /// <summary>All 118 elements ordered by atomic number.</summary>
    /// <remarks>
    /// A read-only view over the private array: the caller can enumerate and index but not cast back to
    /// a mutable <see cref="ChemicalElement"/>[] and corrupt the fact table.
    /// </remarks>
    public static IReadOnlyList<ChemicalElement> All => Array.AsReadOnly(Table);

    /// <summary>Looks up an element by symbol.</summary>
    /// <param name="symbol">The element symbol.</param>
    /// <returns>The element, or null when unknown.</returns>
    /// <remarks>Case-sensitive: symbols are exact, since "Co" is cobalt and "CO" is carbon monoxide.</remarks>
    public static ChemicalElement? BySymbol(string symbol) =>
        Table.FirstOrDefault(element => string.Equals(element.Symbol, symbol, StringComparison.Ordinal));

    /// <summary>Looks up an element by atomic number.</summary>
    /// <param name="atomicNumber">The atomic number.</param>
    /// <returns>The element.</returns>
    /// <remarks>
    /// Total, not partial: the atomic-number type already bounds the key to 1..118, so the lookup cannot miss.
    /// </remarks>
    public static ChemicalElement ByAtomicNumber(AtomicNumber atomicNumber) =>
        Table[atomicNumber.Value - AtomicNumber.Min];

    /// <summary>Looks up an element by name.</summary>
    /// <param name="name">The element name.</param>
    /// <returns>The element, or null when unknown.</returns>
    /// <remarks>Case-insensitive: names are prose, so "gold" and "GOLD" both resolve.</remarks>
    public static ChemicalElement? ByName(string name) =>
        Table.FirstOrDefault(element => string.Equals(element.Name, name, StringComparison.OrdinalIgnoreCase));

    /// <summary>Builds one table entry, validating the atomic number at construction.</summary>
    private static ChemicalElement Element(int atomicNumber, string symbol, string name) =>
        new(new AtomicNumber(atomicNumber), symbol, name);
}
