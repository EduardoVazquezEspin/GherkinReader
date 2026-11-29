namespace GherkinReader.parser;

internal class StopParsing<TContext> : IParser<TContext> where TContext : new()
{
    public bool Parse(string line, GherkinParser<TContext> context)
    {
        if (!string.IsNullOrWhiteSpace(line))
            return false;
        context.State = ParseState.Idle;
        return true;
    }
}