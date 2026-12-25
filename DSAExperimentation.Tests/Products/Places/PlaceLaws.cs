using DSAExperimentation.Products.Places;

namespace DSAExperimentation.Tests.Products.Places;

// The three laws, on every value with every part, and what undoing promises.
internal static class PlaceLaws
{
    public static void AssertAll<TWhole, TPart>(Place<TWhole, TPart> place, IReadOnlyList<TWhole> wholes, IReadOnlyList<TPart> parts)
    {
        Assert.All(wholes, whole => Assert.Equal(whole, place.Replace(whole, place.Read(whole))));
        AssertAll(place.AsOptional(), wholes, parts);
        Assert.All(wholes, whole => Assert.All(parts, part => Assert.Equal(part, place.Read(place.Replace(whole, part)))));
    }

    // Returns how many of the values have the place.
    public static int AssertAll<TWhole, TPart>(
        OptionalPlace<TWhole, TPart> place, IReadOnlyList<TWhole> wholes, IReadOnlyList<TPart> parts)
    {
        var present = 0;
        foreach (var whole in wholes)
        {
            var isPresent = place.TryRead(whole, out var before);
            present += isPresent ? 1 : 0;
            Assert.Equal(whole, isPresent ? place.Replace(whole, before!) : whole);

            foreach (var part in parts)
            {
                var replaced = place.Replace(whole, part, out var undo);

                Assert.Equal(isPresent, place.TryRead(replaced, out var after));
                Assert.Equal(replaced, place.Change(whole, _ => part));
                Assert.Equal(whole, undo(replaced));
                Assert.All(parts, last => Assert.Equal(place.Replace(whole, last), place.Replace(replaced, last)));
                if (isPresent)
                {
                    Assert.Equal(part, after);
                }
                else
                {
                    Assert.Equal(whole, replaced);
                }
            }
        }

        return present;
    }
}
