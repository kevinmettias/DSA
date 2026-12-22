using System.Text;

namespace DSAExperimentation.DataStructures.Sequences.Text;

/// <summary>An immutable balanced text rope with concatenation, slicing and character access.</summary>
public sealed class Rope
{
    private readonly RopeNode? _root;

    private Rope(RopeNode? root) => _root = root;

    /// <summary>The empty rope.</summary>
    public static Rope Empty { get; } = new(null);

    /// <summary>The number of characters.</summary>
    public int Length => _root?.Length ?? 0;

    /// <summary>Builds a rope from text.</summary>
    /// <param name="text">The text.</param>
    /// <returns>The rope.</returns>
    public static Rope From(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        return text.Length == 0 ? Empty : new Rope(new LeafNode(text));
    }

    /// <summary>Concatenates two ropes into a balanced tree.</summary>
    /// <param name="left">The prefix rope.</param>
    /// <param name="right">The suffix rope.</param>
    /// <returns>The concatenated rope.</returns>
    public static Rope Concat(Rope left, Rope right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);

        if (left._root is null)
        {
            return right;
        }

        if (right._root is null)
        {
            return left;
        }

        return new Rope(new BranchNode(left._root, right._root));
    }

    /// <summary>Returns the character at a position.</summary>
    /// <param name="index">The zero-based position.</param>
    /// <returns>The character.</returns>
    public char CharAt(int index)
    {
        if (_root is null || index < 0 || index >= Length)
        {
            throw new ArgumentOutOfRangeException(nameof(index));
        }

        return _root.CharAt(index);
    }

    /// <summary>Returns a rope slice [start, start + length).</summary>
    /// <param name="start">The inclusive start.</param>
    /// <param name="length">The slice length.</param>
    /// <returns>The sliced rope.</returns>
    public Rope Slice(int start, int length)
    {
        if (start < 0 || length < 0 || start + length > Length)
        {
            throw new ArgumentOutOfRangeException(nameof(start));
        }

        return length == 0 ? Empty : new Rope(_root!.Slice(start, length));
    }

    /// <inheritdoc/>
    public override string ToString()
    {
        if (_root is null)
        {
            return string.Empty;
        }

        var builder = new StringBuilder(Length);
        _root.AppendTo(builder);
        return builder.ToString();
    }

    private abstract class RopeNode
    {
        public abstract int Length { get; }

        public abstract char CharAt(int index);

        public abstract RopeNode Slice(int start, int length);

        public abstract void AppendTo(StringBuilder builder);
    }

    private sealed class LeafNode : RopeNode
    {
        private readonly string _text;

        public LeafNode(string text) => _text = text;

        public override int Length => _text.Length;

        public override char CharAt(int index) => _text[index];

        public override RopeNode Slice(int start, int length) => new LeafNode(_text.Substring(start, length));

        public override void AppendTo(StringBuilder builder) => builder.Append(_text);
    }

    private sealed class BranchNode : RopeNode
    {
        private readonly RopeNode _left;
        private readonly RopeNode _right;

        public BranchNode(RopeNode left, RopeNode right)
        {
            _left = left;
            _right = right;
        }

        public override int Length => _left.Length + _right.Length;

        public override char CharAt(int index) =>
            index < _left.Length ? _left.CharAt(index) : _right.CharAt(index - _left.Length);

        public override RopeNode Slice(int start, int length)
        {
            if (start + length <= _left.Length)
            {
                return _left.Slice(start, length);
            }

            if (start >= _left.Length)
            {
                return _right.Slice(start - _left.Length, length);
            }

            var leftLength = _left.Length - start;
            return new BranchNode(
                _left.Slice(start, leftLength),
                _right.Slice(0, length - leftLength));
        }

        public override void AppendTo(StringBuilder builder)
        {
            _left.AppendTo(builder);
            _right.AppendTo(builder);
        }
    }
}
