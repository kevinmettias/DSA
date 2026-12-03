namespace DSAExperimentation.Benchmarks.Generators;

// Whether a strategy states that it may leave the inputs it is handed changed (RewritesInputAttribute),
// as StrategyShape and ScriptShape carry it: a generated arm copies its calls' inputs only when it does.
internal enum InputRewrite
{
    Kept,
    Allowed,
}
