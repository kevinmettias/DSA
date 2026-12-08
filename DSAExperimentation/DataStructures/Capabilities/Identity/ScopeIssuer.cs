namespace DSAExperimentation.DataStructures.Capabilities.Identity;

// The scope of a name (program B, B2): a handle, a stored position or an index means something only in
// the structure that issued it, so an issuer stamps its names with an id of its own and refuses a name
// carrying another's. This hands out those ids, one per issuer instance, from 1 upward, so 0 - the
// default of every name - belongs to no issuer and a default name resolves nowhere.
//
// The counter is process-wide, the one piece of shared state an identity needs, as an object's own
// identity is; it holds no per-call state (ARCHITECTURE section 12.4 forbids that, not this). After
// int.MaxValue issuers it wraps, skipping 0, past which two issuers made 2^32 apart could share an id.
/// <summary>Hands out a distinct scope id to each issuer of names, never 0.</summary>
internal static class ScopeIssuer
{
    private static int _last;

    // A scope id no other issuer has been given, short of 2^32 issuers.
    internal static int Next()
    {
        int scope;

        do
        {
            scope = Interlocked.Increment(ref _last);
        } while (scope == 0);

        return scope;
    }
}
