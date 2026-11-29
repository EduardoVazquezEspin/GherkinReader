namespace GherkinReader.parser;

internal class ParseDescription<TContext> : IParser<TContext> where TContext : new()
{
    public bool Parse(string line, GherkinParser<TContext> context)
    {
        context.File.Description.Add(line);
        return true;
    }
}