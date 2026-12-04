namespace DSAExperimentation.LeetCode.Catalog.Sync.Dataset;

// One case the importer left out, named so a report can say what was lost and why: its question,
// the reason, and the dataset's own input and output text. It is the measurement P2.8 records
// before deciding whether a reason should become a promise instead.
internal sealed record DroppedCase(string TitleSlug, DatasetDropReason Reason, string Input, string? Output);
