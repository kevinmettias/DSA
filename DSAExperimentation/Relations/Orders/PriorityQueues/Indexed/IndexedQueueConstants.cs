namespace DSAExperimentation.Relations.Orders.PriorityQueues.Indexed;

// What every queue over keys says alike: the mark of a key that is not held, in the place its position would be, and the two
// refusals of the contract.
internal static class IndexedQueueConstants
{
    public const int Absent = -1;
    public const string KeyPresentMessage = "The key is already in the queue.";
    public const string KeyAbsentMessage = "The key is not in the queue.";
}
