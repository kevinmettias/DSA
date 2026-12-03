// The learning program (ARCHITECTURE 21.4): the concept index's model, and the commands that write
// the index and the study views. Its commands are added by the items that build them - `index` in
// P1.2 and `pages` in P1.5 - so until then it has no verb, and an unknown one is refused rather than
// silently ignored.
const int NoCommandExitCode = 2;

if (args.Length > 0)
{
    Console.Error.WriteLine($"Unknown command '{args[0]}'. The learning program has no command yet.");
    return NoCommandExitCode;
}

return 0;
