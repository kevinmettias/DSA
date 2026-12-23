using DSAExperimentation.Domain.Mathematics.Algebra.KTheory;
using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

/// <summary>Finite symplectic geometry, Hamiltonian-flow and Poisson-bracket witnesses.</summary>
public static class SymplecticModels
{
    /// <summary>The canonical symplectic 2-form matrix ω on (q, p) phase space.</summary>
    public static double[,] CanonicalForm => new double[,] { { 0, 1 }, { -1, 0 } };

    /// <summary>Checks that a constant two-by-two skew form is nondegenerate (automatically closed in two dimensions).</summary>
    /// <param name="form">The two-by-two 2-form matrix.</param>
    /// <returns>True when the matrix is skew-symmetric with nonzero determinant.</returns>
    public static bool IsClosedNondegenerate(double[,] form)
    {
        ArgumentNullException.ThrowIfNull(form);
        if (form.GetLength(0) != 2 || form.GetLength(1) != 2)
        {
            return false;
        }

        var skew = Math.Abs(form[0, 0]) <= 1e-9 && Math.Abs(form[1, 1]) <= 1e-9
            && Math.Abs(form[0, 1] + form[1, 0]) <= 1e-9;
        var determinant = (form[0, 0] * form[1, 1]) - (form[0, 1] * form[1, 0]);
        return skew && Math.Abs(determinant) > 1e-9;
    }

    /// <summary>The determinant of the harmonic-oscillator Hamiltonian flow (Liouville area preservation).</summary>
    /// <param name="timeStep">The flow time.</param>
    /// <param name="frequency">The oscillator frequency.</param>
    /// <returns>The flow matrix determinant, equal to one.</returns>
    public static double FlowDeterminant(double timeStep, double frequency = 1.0)
    {
        var cosine = Math.Cos(frequency * timeStep);
        var sine = Math.Sin(frequency * timeStep);
        var a = cosine;
        var b = sine / frequency;
        var c = -frequency * sine;
        var d = cosine;
        return (a * d) - (b * c);
    }

    /// <summary>The canonical Poisson bracket {f,g} = ∂_q f ∂_p g − ∂_p f ∂_q g.</summary>
    /// <param name="first">The first observable f(q,p).</param>
    /// <param name="second">The second observable g(q,p).</param>
    /// <param name="q">The position coordinate.</param>
    /// <param name="p">The momentum coordinate.</param>
    /// <param name="step">The finite-difference step.</param>
    /// <returns>The bracket value.</returns>
    public static double PoissonBracket(
        Func<double, double, double> first,
        Func<double, double, double> second,
        double q,
        double p,
        double step = 1e-5)
    {
        ArgumentNullException.ThrowIfNull(first);
        ArgumentNullException.ThrowIfNull(second);
        if (step <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(step));
        }

        var dqFirst = (first(q + step, p) - first(q - step, p)) / (2 * step);
        var dpFirst = (first(q, p + step) - first(q, p - step)) / (2 * step);
        var dqSecond = (second(q + step, p) - second(q - step, p)) / (2 * step);
        var dpSecond = (second(q, p + step) - second(q, p - step)) / (2 * step);
        return (dqFirst * dpSecond) - (dpFirst * dqSecond);
    }

    /// <summary>Computes the Legendre transform H(p) = sup_v (p v − L(v)) on a finite velocity grid.</summary>
    /// <param name="lagrangian">The Lagrangian L(v).</param>
    /// <param name="momentum">The momentum p.</param>
    /// <returns>The Hamiltonian value.</returns>
    public static double LegendreHamiltonian(Func<double, double> lagrangian, double momentum)
    {
        ArgumentNullException.ThrowIfNull(lagrangian);
        var best = double.NegativeInfinity;
        for (var step = -4000; step <= 4000; step++)
        {
            var velocity = step / 1000.0;
            best = Math.Max(best, (momentum * velocity) - lagrangian(velocity));
        }

        return best;
    }
}

/// <summary>Finite Noether moment-map and symmetry-conservation witnesses.</summary>
public static class NoetherModels
{
    /// <summary>The rotational moment map (angular momentum) q_x p_y − q_y p_x.</summary>
    /// <param name="qx">The q_x coordinate.</param>
    /// <param name="qy">The q_y coordinate.</param>
    /// <param name="px">The p_x momentum.</param>
    /// <param name="py">The p_y momentum.</param>
    /// <returns>The angular momentum.</returns>
    public static double AngularMomentum(double qx, double qy, double px, double py) =>
        (qx * py) - (qy * px);

    /// <summary>Checks invariance of angular momentum under simultaneous SO(2) rotation of q and p.</summary>
    /// <param name="qx">The q_x coordinate.</param>
    /// <param name="qy">The q_y coordinate.</param>
    /// <param name="px">The p_x momentum.</param>
    /// <param name="py">The p_y momentum.</param>
    /// <param name="angle">The rotation angle.</param>
    /// <param name="tolerance">The numerical tolerance.</param>
    /// <returns>True when the moment map is invariant.</returns>
    public static bool AngularMomentumIsRotationInvariant(
        double qx, double qy, double px, double py, double angle, double tolerance = 1e-9)
    {
        var cosine = Math.Cos(angle);
        var sine = Math.Sin(angle);
        var rotatedQx = (cosine * qx) - (sine * qy);
        var rotatedQy = (sine * qx) + (cosine * qy);
        var rotatedPx = (cosine * px) - (sine * py);
        var rotatedPy = (sine * px) + (cosine * py);
        var original = AngularMomentum(qx, qy, px, py);
        var rotated = AngularMomentum(rotatedQx, rotatedQy, rotatedPx, rotatedPy);
        return Math.Abs(original - rotated) <= tolerance;
    }
}

/// <summary>Finite Heisenberg Lie-algebra commutator and uncertainty-bound witnesses.</summary>
public static class HeisenbergLieAlgebra
{
    /// <summary>Commutators of the basis X=0, P=1, I=2 with [X,P] = iħ I.</summary>
    /// <param name="first">First basis index.</param>
    /// <param name="second">Second basis index.</param>
    /// <param name="hbar">The reduced Planck constant ħ.</param>
    /// <returns>The complex coefficient of the identity in [first, second].</returns>
    public static (double Real, double Imaginary) Commutator(int first, int second, double hbar = 1.0)
    {
        if (first is < 0 or > 2 || second is < 0 or > 2)
        {
            throw new ArgumentOutOfRangeException(nameof(first));
        }

        if (first == 0 && second == 1)
        {
            return (0, hbar);
        }

        if (first == 1 && second == 0)
        {
            return (0, -hbar);
        }

        return (0, 0);
    }

    /// <summary>Checks antisymmetry and the Jacobi identity on the basis.</summary>
    /// <param name="hbar">The reduced Planck constant ħ.</param>
    /// <returns>True when the bracket is anti-symmetric and satisfies Jacobi.</returns>
    public static bool SatisfiesLieAxioms(double hbar = 1.0)
    {
        for (var first = 0; first < 3; first++)
        {
            for (var second = 0; second < 3; second++)
            {
                var forward = Commutator(first, second, hbar);
                var backward = Commutator(second, first, hbar);
                if (Math.Abs(forward.Real + backward.Real) > 1e-12
                    || Math.Abs(forward.Imaginary + backward.Imaginary) > 1e-12)
                {
                    return false;
                }
            }
        }

        for (var first = 0; first < 3; first++)
        {
            for (var second = 0; second < 3; second++)
            {
                for (var third = 0; third < 3; third++)
                {
                    // The commutator lies in the central span{I}; nested brackets therefore
                    // vanish and the Jacobi sum is zero, but check the centrality explicitly.
                    var firstTerm = Multiply(Commutator(second, third, hbar), Commutator(first, 2, hbar));
                    var secondTerm = Multiply(Commutator(third, first, hbar), Commutator(second, 2, hbar));
                    var thirdTerm = Multiply(Commutator(first, second, hbar), Commutator(third, 2, hbar));
                    if (Math.Abs(firstTerm.Real + secondTerm.Real + thirdTerm.Real) > 1e-12
                        || Math.Abs(firstTerm.Imaginary + secondTerm.Imaginary + thirdTerm.Imaginary) > 1e-12)
                    {
                        return false;
                    }
                }
            }
        }

        return true;
    }

    private static (double Real, double Imaginary) Multiply(
        (double Real, double Imaginary) left, (double Real, double Imaginary) right) =>
        ((left.Real * right.Real) - (left.Imaginary * right.Imaginary),
            (left.Real * right.Imaginary) + (left.Imaginary * right.Real));
}

/// <summary>Robertson commutator uncertainty bound witnesses.</summary>
public static class UncertaintyPrinciple
{
    /// <summary>Checks Δx Δp ≥ |⟨[x,p]⟩|/2.</summary>
    /// <param name="deltaX">The x uncertainty Δx.</param>
    /// <param name="deltaP">The p uncertainty Δp.</param>
    /// <param name="commutatorExpectation">The expectation of the commutator.</param>
    /// <param name="tolerance">The numerical tolerance.</param>
    /// <returns>True when the Robertson inequality holds.</returns>
    public static bool SatisfiesRobertson(
        double deltaX, double deltaP, double commutatorExpectation, double tolerance = 1e-12) =>
        (deltaX * deltaP) + tolerance >= Math.Abs(commutatorExpectation) / 2.0;

    /// <summary>The right-hand commutator bound |commutator|/2.</summary>
    /// <param name="commutatorExpectation">The commutator expectation magnitude.</param>
    /// <returns>The bound.</returns>
    public static double Bound(double commutatorExpectation) => Math.Abs(commutatorExpectation) / 2.0;
}

/// <summary>Finite gauge-curvature and index-theorem witnesses.</summary>
public static class GaugeSpine
{
    /// <summary>The U(1) curvature F_01 = dA at a point.</summary>
    /// <param name="connection">The connection.</param>
    /// <param name="x">The x coordinate.</param>
    /// <param name="y">The y coordinate.</param>
    /// <returns>The curvature component.</returns>
    public static double Curvature(U1Connection connection, double x, double y) =>
        Electromagnetism.FieldTensor(connection, x, y);

    /// <summary>Checks that a pure-gradient gauge shift leaves curvature unchanged.</summary>
    /// <param name="connection">The connection.</param>
    /// <param name="gradient0">The ∂_0 χ gradient.</param>
    /// <param name="gradient1">The ∂_1 χ gradient.</param>
    /// <param name="x">The x coordinate.</param>
    /// <param name="y">The y coordinate.</param>
    /// <param name="tolerance">The numerical tolerance.</param>
    /// <returns>True when the curvature is gauge invariant.</returns>
    public static bool GaugeShiftPreservesCurvature(
        U1Connection connection,
        Func<double, double, double> gradient0,
        Func<double, double, double> gradient1,
        double x,
        double y,
        double tolerance = 1e-9)
    {
        var before = Curvature(connection, x, y);
        var after = Curvature(connection.GaugeShift(gradient0, gradient1), x, y);
        return Math.Abs(before - after) <= tolerance;
    }
}

/// <summary>Finite Atiyah-Singer index/Euler-characteristic witness.</summary>
public static class IndexSpine
{
    /// <summary>The Fredholm index as the alternating sum of Betti numbers.</summary>
    /// <param name="bettiNumbers">Finite Betti numbers.</param>
    /// <returns>The topological characteristic number.</returns>
    public static int AtiyahSingerWitness(IReadOnlyList<int> bettiNumbers)
    {
        ArgumentNullException.ThrowIfNull(bettiNumbers);
        var alternating = 0;
        for (var index = 0; index < bettiNumbers.Count; index++)
        {
            alternating += (index % 2 == 0 ? 1 : -1) * bettiNumbers[index];
        }

        var kTheoryTopological = DSAExperimentation.Domain.Mathematics.Algebra.KTheory.KTheory
            .HomologyEulerCharacteristic(bettiNumbers);
        if (kTheoryTopological != alternating)
        {
            throw new InvalidOperationException("Analytic and K-theory topological index witnesses disagree.");
        }

        return alternating;
    }

    /// <summary>Compares the analytic Fredholm index with the topological alternating sum.</summary>
    /// <param name="kernelDimension">The kernel dimension.</param>
    /// <param name="cokernelDimension">The cokernel dimension.</param>
    /// <param name="bettiNumbers">The Betti numbers.</param>
    /// <returns>True when analytic and topological indices agree.</returns>
    public static bool MatchesTopologicalIndex(
        int kernelDimension, int cokernelDimension, IReadOnlyList<int> bettiNumbers) =>
        (kernelDimension - cokernelDimension) == AtiyahSingerWitness(bettiNumbers);
}

/// <summary>Finite Stone-von Neumann uniqueness witness via the irreducible Pauli/Weyl algebra.</summary>
public static class StoneVonNeumann
{
    /// <summary>Verifies the Weyl anti-commutation and full 2×2 matrix algebra span generated by X and Z.</summary>
    /// <returns>True when the Pauli pair generates the full matrix algebra, whose commutant is scalar.</returns>
    public static bool UniqueIrreducibleRepresentationWitness()
    {
        var x = QuantumMechanics.PauliX;
        var z = QuantumMechanics.PauliZ;
        var identity = ComplexMatrix2.Identity;
        if (!Equal(x * x, identity) || !Equal(z * z, identity))
        {
            return false;
        }

        var anticommutator = Add(x * z, z * x);
        if (!IsZero(anticommutator))
        {
            return false;
        }

        var xz = x * z;
        ComplexMatrix2[] basis = [identity, x, z, xz];
        for (var first = 0; first < basis.Length; first++)
        {
            for (var second = 0; second < basis.Length; second++)
            {
                var inner = Trace(Adjoint(basis[first]) * basis[second]);
                if (first == second)
                {
                    if (Math.Abs(inner.Real - 2.0) > 1e-9 || Math.Abs(inner.Imaginary) > 1e-9)
                    {
                        return false;
                    }
                }
                else if (inner.Magnitude > 1e-9)
                {
                    return false;
                }
            }
        }

        return true;
    }

    /// <summary>Finite Weyl pair uniqueness witness: clock/shift commutant is scalar and DFT is unitary.</summary>
    /// <param name="dimension">The Weyl dimension N, at least two.</param>
    /// <returns>True when the Weyl relation holds and the commutant dimension is one.</returns>
    public static bool FiniteWeylUniquenessWitness(int dimension)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(dimension, 2);
        var omega = new Complex(Math.Cos(2 * Math.PI / dimension), Math.Sin(2 * Math.PI / dimension));
        var shift = new Complex[dimension, dimension];
        var clock = new Complex[dimension, dimension];
        var power = Complex.One;
        for (var index = 0; index < dimension; index++)
        {
            shift[(index + 1) % dimension, index] = Complex.One;
            clock[index, index] = power;
            power *= omega;
        }

        var zx = MultiplyMatrix(clock, shift);
        var xz = MultiplyMatrix(shift, clock);
        if (!IsZeroMatrix(SubtractMatrix(zx, ScaleMatrix(xz, omega))))
        {
            return false;
        }

        var variables = dimension * dimension;
        var equations = new Complex[2 * dimension * dimension, variables];
        var row = 0;
        for (var i = 0; i < dimension; i++)
        {
            for (var j = 0; j < dimension; j++)
            {
                for (var k = 0; k < dimension; k++)
                {
                    if (shift[k, j] != Complex.Zero)
                    {
                        equations[row, (i * dimension) + k] += shift[k, j];
                    }

                    if (shift[i, k] != Complex.Zero)
                    {
                        equations[row, (k * dimension) + j] -= shift[i, k];
                    }
                }

                row++;
            }
        }

        for (var i = 0; i < dimension; i++)
        {
            for (var j = 0; j < dimension; j++)
            {
                for (var k = 0; k < dimension; k++)
                {
                    if (clock[k, j] != Complex.Zero)
                    {
                        equations[row, (i * dimension) + k] += clock[k, j];
                    }

                    if (clock[i, k] != Complex.Zero)
                    {
                        equations[row, (k * dimension) + j] -= clock[i, k];
                    }
                }

                row++;
            }
        }

        var rank = ComplexRank(equations, variables);
        if (variables - rank != 1)
        {
            return false;
        }

        // Discrete Fourier transform is unitary and conjugates shift into a diagonal momentum matrix.
        var dft = new Complex[dimension, dimension];
        var inverse = new Complex[dimension, dimension];
        var scale = 1.0 / Math.Sqrt(dimension);
        for (var i = 0; i < dimension; i++)
        {
            for (var j = 0; j < dimension; j++)
            {
                var angle = 2 * Math.PI * i * j / dimension;
                dft[i, j] = new Complex(scale * Math.Cos(angle), -scale * Math.Sin(angle));
                inverse[i, j] = new Complex(scale * Math.Cos(angle), scale * Math.Sin(angle));
            }
        }

        return IsZeroMatrix(SubtractMatrix(MultiplyMatrix(dft, inverse), IdentityMatrix(dimension)));
    }

    private static Complex[,] MultiplyMatrix(Complex[,] left, Complex[,] right)
    {
        var size = left.GetLength(0);
        var result = new Complex[size, size];
        for (var i = 0; i < size; i++)
        {
            for (var j = 0; j < size; j++)
            {
                var sum = Complex.Zero;
                for (var k = 0; k < size; k++)
                {
                    sum += left[i, k] * right[k, j];
                }

                result[i, j] = sum;
            }
        }

        return result;
    }

    private static Complex[,] ScaleMatrix(Complex[,] matrix, Complex scalar)
    {
        var size = matrix.GetLength(0);
        var result = new Complex[size, size];
        for (var i = 0; i < size; i++)
        {
            for (var j = 0; j < size; j++)
            {
                result[i, j] = matrix[i, j] * scalar;
            }
        }

        return result;
    }

    private static Complex[,] SubtractMatrix(Complex[,] left, Complex[,] right)
    {
        var size = left.GetLength(0);
        var result = new Complex[size, size];
        for (var i = 0; i < size; i++)
        {
            for (var j = 0; j < size; j++)
            {
                result[i, j] = left[i, j] - right[i, j];
            }
        }

        return result;
    }

    private static Complex[,] IdentityMatrix(int size)
    {
        var result = new Complex[size, size];
        for (var index = 0; index < size; index++)
        {
            result[index, index] = Complex.One;
        }

        return result;
    }

    private static bool IsZeroMatrix(Complex[,] matrix)
    {
        foreach (var value in matrix)
        {
            if (value.Magnitude > 1e-9)
            {
                return false;
            }
        }

        return true;
    }

    private static int ComplexRank(Complex[,] matrix, int columns)
    {
        var rows = matrix.GetLength(0);
        var rank = 0;
        for (var column = 0; column < columns && rank < rows; column++)
        {
            var pivot = rank;
            for (var row = rank + 1; row < rows; row++)
            {
                if (matrix[row, column].Magnitude > matrix[pivot, column].Magnitude)
                {
                    pivot = row;
                }
            }

            if (matrix[pivot, column].Magnitude < 1e-12)
            {
                continue;
            }

            for (var inner = 0; inner < columns; inner++)
            {
                (matrix[rank, inner], matrix[pivot, inner]) = (matrix[pivot, inner], matrix[rank, inner]);
            }

            var scale = matrix[rank, column];
            for (var row = rank + 1; row < rows; row++)
            {
                var factor = matrix[row, column] / scale;
                if (factor.Magnitude < 1e-15)
                {
                    continue;
                }

                for (var inner = column; inner < columns; inner++)
                {
                    matrix[row, inner] -= factor * matrix[rank, inner];
                }
            }

            rank++;
        }

        return rank;
    }

    private static ComplexMatrix2 Add(ComplexMatrix2 left, ComplexMatrix2 right) => left + right;

    private static ComplexMatrix2 Adjoint(ComplexMatrix2 matrix) =>
        new(Complex.Conjugate(matrix.A), Complex.Conjugate(matrix.C),
            Complex.Conjugate(matrix.B), Complex.Conjugate(matrix.D));

    private static Complex Trace(ComplexMatrix2 matrix) => matrix.A + matrix.D;

    private static bool Equal(ComplexMatrix2 left, ComplexMatrix2 right) =>
        (left.A - right.A).Magnitude < 1e-9
        && (left.B - right.B).Magnitude < 1e-9
        && (left.C - right.C).Magnitude < 1e-9
        && (left.D - right.D).Magnitude < 1e-9;

    private static bool IsZero(ComplexMatrix2 matrix) =>
        Equal(matrix, ComplexMatrix2.Zero);
}

/// <summary>Finite non-abelian SU(2) Yang-Mills curvature F = dA + A∧A witness.</summary>
public static class YangMills
{
    /// <summary>Computes SU(2) curvature from two Pauli-generator components and derivative terms.</summary>
    /// <param name="firstField">Coefficient of A_0 along Pauli X.</param>
    /// <param name="secondField">Coefficient of A_1 along Pauli Y.</param>
    /// <param name="derivative0A1">The ∂_0 A_1 derivative coefficient.</param>
    /// <param name="derivative1A0">The ∂_1 A_0 derivative coefficient.</param>
    /// <returns>The 2×2 field-strength matrix.</returns>
    public static ComplexMatrix2 Su2Curvature(
        double firstField, double secondField, double derivative0A1 = 0.0, double derivative1A0 = 0.0)
    {
        var x = QuantumMechanics.PauliX;
        var y = QuantumMechanics.PauliY;
        var a0 = Scale(x, firstField);
        var a1 = Scale(y, secondField);
        var derivative = Add(Scale(y, derivative0A1), Scale(x, -derivative1A0));
        var commutator = Subtract(a0 * a1, a1 * a0);
        return Add(derivative, commutator);
    }

    /// <summary>Checks that the non-abelian commutator term is nonzero for orthogonal SU(2) fields.</summary>
    /// <param name="firstField">Coefficient of A_0 along Pauli X.</param>
    /// <param name="secondField">Coefficient of A_1 along Pauli Y.</param>
    /// <returns>True when F includes a nonzero A∧A commutator contribution.</returns>
    public static bool NonAbelianTermIsNonzero(double firstField, double secondField)
    {
        var curvature = Su2Curvature(firstField, secondField);
        return curvature.A.Magnitude + curvature.B.Magnitude
            + curvature.C.Magnitude + curvature.D.Magnitude > 1e-9;
    }

    /// <summary>Checks that commuting U(1) fields have zero commutator contribution.</summary>
    /// <param name="firstField">The first U(1) field value.</param>
    /// <param name="secondField">The second U(1) field value.</param>
    /// <returns>True when the matrix commutator vanishes.</returns>
    public static bool AbelianFieldsCommute(double firstField, double secondField)
    {
        var identity = ComplexMatrix2.Identity;
        var a0 = Scale(identity, firstField);
        var a1 = Scale(identity, secondField);
        var commutator = Subtract(a0 * a1, a1 * a0);
        return commutator.A.Magnitude + commutator.B.Magnitude
            + commutator.C.Magnitude + commutator.D.Magnitude <= 1e-9;
    }

    private static ComplexMatrix2 Scale(ComplexMatrix2 matrix, double scalar) =>
        new(matrix.A * scalar, matrix.B * scalar, matrix.C * scalar, matrix.D * scalar);

    private static ComplexMatrix2 Add(ComplexMatrix2 left, ComplexMatrix2 right) => left + right;

    private static ComplexMatrix2 Subtract(ComplexMatrix2 left, ComplexMatrix2 right) =>
        new(left.A - right.A, left.B - right.B, left.C - right.C, left.D - right.D);
}

/// <summary>Finite combinatorial Dirac operator index = topological Euler characteristic.</summary>
public static class DiracIndexSpine
{
    /// <summary>Builds the Hodge-Dirac matrix D = d + d* on vertices and edges of a graph.</summary>
    /// <param name="vertexCount">The number of vertices.</param>
    /// <param name="edges">Undirected graph edges.</param>
    /// <returns>The (V+E)×(V+E) Dirac matrix.</returns>
    public static double[,] DiracMatrix(int vertexCount, IReadOnlyList<(int First, int Second)> edges)
    {
        ArgumentNullException.ThrowIfNull(edges);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(vertexCount);
        var edgeCount = edges.Count;
        var matrix = new double[vertexCount + edgeCount, vertexCount + edgeCount];
        for (var edgeIndex = 0; edgeIndex < edgeCount; edgeIndex++)
        {
            var (first, second) = edges[edgeIndex];
            if (first < 0 || first >= vertexCount || second < 0 || second >= vertexCount)
            {
                throw new ArgumentOutOfRangeException(nameof(edges));
            }

            var edgeRow = vertexCount + edgeIndex;
            matrix[first, edgeRow] = -1;
            matrix[second, edgeRow] = 1;
            matrix[edgeRow, first] = -1;
            matrix[edgeRow, second] = 1;
        }

        return matrix;
    }

    /// <summary>Computes the Dirac index as dim ker D+ minus dim ker D− and compares to χ = V−E.</summary>
    /// <param name="vertexCount">The number of vertices.</param>
    /// <param name="edges">Undirected graph edges.</param>
    /// <returns>The Dirac index and topological Euler characteristic.</returns>
    public static (int DiracIndex, int EulerCharacteristic) Compute(
        int vertexCount, IReadOnlyList<(int First, int Second)> edges)
    {
        var incidence = new double[edges.Count, vertexCount];
        for (var edgeIndex = 0; edgeIndex < edges.Count; edgeIndex++)
        {
            var (first, second) = edges[edgeIndex];
            incidence[edgeIndex, first] = -1;
            incidence[edgeIndex, second] = 1;
        }

        var rank = Rank(incidence);
        var kernelVertex = vertexCount - rank;
        var kernelEdge = edges.Count - rank;
        return (kernelVertex - kernelEdge, vertexCount - edges.Count);
    }

    /// <summary>Computes the simplicial Hodge-Dirac index for vertices, edges and faces.</summary>
    /// <param name="vertexCount">The number of vertices.</param>
    /// <param name="edges">Undirected 1-simplices.</param>
    /// <param name="triangles">Oriented 2-simplices as vertex triples.</param>
    /// <returns>The Dirac index from even/odd matrix ranks and the Euler characteristic V−E+F.</returns>
    public static (int DiracIndex, int EulerCharacteristic) ComputeSimplicial(
        int vertexCount, IReadOnlyList<(int First, int Second)> edges, IReadOnlyList<(int A, int B, int C)> triangles)
    {
        ArgumentNullException.ThrowIfNull(edges);
        ArgumentNullException.ThrowIfNull(triangles);
        var edgeIndex = new Dictionary<(int, int), (int Index, bool Forward)>();
        for (var index = 0; index < edges.Count; index++)
        {
            var (first, second) = edges[index];
            var key = first <= second ? (first, second) : (second, first);
            edgeIndex[key] = (index, first <= second);
        }

        // D_plus maps even cochains (0- and 2-forms) to odd cochains (1-forms).
        var evenCount = vertexCount + triangles.Count;
        var oddCount = edges.Count;
        var dPlus = new double[oddCount, evenCount];
        for (var edge = 0; edge < edges.Count; edge++)
        {
            var (first, second) = edges[edge];
            if (first >= 0 && first < vertexCount)
            {
                dPlus[edge, first] = -1;
            }

            if (second >= 0 && second < vertexCount)
            {
                dPlus[edge, second] = 1;
            }
        }

        for (var triangle = 0; triangle < triangles.Count; triangle++)
        {
            var (a, b, c) = triangles[triangle];
            AddBoundaryEdge(dPlus, edgeIndex, triangle, vertexCount, a, b);
            AddBoundaryEdge(dPlus, edgeIndex, triangle, vertexCount, b, c);
            AddBoundaryEdge(dPlus, edgeIndex, triangle, vertexCount, c, a);
        }

        var rank = RankCopy(dPlus);
        var evenKernel = evenCount - rank;
        var oddKernel = oddCount - rank;
        return (evenKernel - oddKernel, vertexCount - edges.Count + triangles.Count);
    }

    private static void AddBoundaryEdge(
        double[,] dPlus,
        Dictionary<(int, int), (int Index, bool Forward)> edgeIndex,
        int triangle,
        int vertexCount,
        int from,
        int to)
    {
        var key = from <= to ? (from, to) : (to, from);
        if (!edgeIndex.TryGetValue(key, out var info))
        {
            throw new ArgumentException("Triangle boundary references an unknown edge.");
        }

        var matchesStoredOrientation = (from <= to) == info.Forward;
        dPlus[info.Index, vertexCount + triangle] += matchesStoredOrientation ? 1 : -1;
    }

    private static int RankCopy(double[,] source)
    {
        var copy = (double[,])source.Clone();
        return Rank(copy);
    }

    private static int Rank(double[,] matrix)
    {
        var rows = matrix.GetLength(0);
        var columns = matrix.GetLength(1);
        var rank = 0;
        for (var column = 0; column < columns && rank < rows; column++)
        {
            var pivot = rank;
            for (var row = rank + 1; row < rows; row++)
            {
                if (Math.Abs(matrix[row, column]) > Math.Abs(matrix[pivot, column]))
                {
                    pivot = row;
                }
            }

            if (Math.Abs(matrix[pivot, column]) < 1e-12)
            {
                continue;
            }

            for (var inner = 0; inner < columns; inner++)
            {
                (matrix[rank, inner], matrix[pivot, inner]) = (matrix[pivot, inner], matrix[rank, inner]);
            }

            var scale = matrix[rank, column];
            for (var row = rank + 1; row < rows; row++)
            {
                var factor = matrix[row, column] / scale;
                if (Math.Abs(factor) < 1e-15)
                {
                    continue;
                }

                for (var inner = column; inner < columns; inner++)
                {
                    matrix[row, inner] -= factor * matrix[rank, inner];
                }
            }

            rank++;
        }

        return rank;
    }
}

/// <summary>Finite statistical-mechanics partition and free-energy relations.</summary>
public static class StatisticalMechanicsSpine
{
    /// <summary>The partition function Z(β) = Σ g(E) e^{−βE} as a Laplace transform of the density.</summary>
    /// <param name="states">Energy levels and degeneracies.</param>
    /// <param name="beta">The inverse temperature β.</param>
    /// <returns>The partition function.</returns>
    public static double PartitionFromDensity(
        IReadOnlyList<(double Energy, double Degeneracy)> states, double beta)
    {
        ArgumentNullException.ThrowIfNull(states);
        var total = 0.0;
        foreach (var (energy, degeneracy) in states)
        {
            total += degeneracy * Math.Exp(-beta * energy);
        }

        return total;
    }

    /// <summary>The Helmholtz free energy F = −k_B T log Z.</summary>
    /// <param name="partitionFunction">The partition function Z, positive.</param>
    /// <param name="temperature">The positive temperature T.</param>
    /// <param name="boltzmannConstant">The Boltzmann constant kB.</param>
    /// <returns>The free energy.</returns>
    public static double FreeEnergy(
        double partitionFunction, double temperature, double boltzmannConstant = 1.0)
    {
        if (partitionFunction <= 0 || temperature <= 0 || boltzmannConstant <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(partitionFunction));
        }

        return -boltzmannConstant * temperature * Math.Log(partitionFunction);
    }
}
