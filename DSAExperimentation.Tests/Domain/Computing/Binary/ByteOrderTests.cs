using System.Buffers.Binary;
using DSAExperimentation.Domain.Computing.Binary;

namespace DSAExperimentation.Tests.Domain.Computing.Binary;

// Both orders against .NET's own readers and writers, and at a width it has none for, three bytes.
public sealed partial class ByteOrderTests
{
    private const ulong Number = 0x0123_4567_89AB_CDEF;

    [Fact]
    public void Write_EightBytes_IsWhatDotNetWrites()
    {
        var (little, big, expected) = (new byte[8], new byte[8], new byte[8]);
        ByteOrder<LittleEndian>.Write(Number, little);
        ByteOrder<BigEndian>.Write(Number, big);

        BinaryPrimitives.WriteUInt64LittleEndian(expected, Number);
        Assert.Equal(expected, little);
        BinaryPrimitives.WriteUInt64BigEndian(expected, Number);
        Assert.Equal(expected, big);
    }

    [Fact]
    public void Read_ThreeBytes_CountsThemFromTheOrdersEnd()
    {
        Assert.Equal(0x030201UL, ByteOrder<LittleEndian>.Read([1, 2, 3]));
        Assert.Equal(0x010203UL, ByteOrder<BigEndian>.Read([1, 2, 3]));
        Assert.Equal(0UL, ByteOrder<BigEndian>.Read([]));
    }

    [Fact]
    public void Read_WhatWasWritten_IsTheLowBytesOfTheNumber()
    {
        for (var width = 0; width <= 8; width++)
        {
            var bytes = new byte[width];
            var expected = width == 8 ? Number : Number & ((1UL << (8 * width)) - 1);
            ByteOrder<LittleEndian>.Write(Number, bytes);
            Assert.Equal(expected, ByteOrder<LittleEndian>.Read(bytes));
            ByteOrder<BigEndian>.Write(Number, bytes);
            Assert.Equal(expected, ByteOrder<BigEndian>.Read(bytes));
        }
    }

    [Fact]
    public void ReadAndWrite_MoreThanEightBytes_Throw()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => ByteOrder<BigEndian>.Read(new byte[9]));
        Assert.Throws<ArgumentOutOfRangeException>(() => ByteOrder<BigEndian>.Write(1, new byte[9]));
    }
}
