using System.Text.RegularExpressions;
using GherkinReader.model;

namespace GherkinReader.parser;

internal class ParseVerb<TContext>(Verb? allowedVerb = null) : IParser<TContext> where TContext : new()
{
    private readonly Regex _sentenceRegex = new(@"^\s*(?<verb>(Given|When|Then|And))\s*(?<content>.*)\s*$", RegexOptions.IgnoreCase);
    public bool Parse(string line, GherkinParser<TContext> context)
    {
        var match = _sentenceRegex.Match(line);
        if (!match.Success)
            return false;

        var verbStr = match.Groups["verb"].Value;
        var verb = context.GetVerb(verbStr) ?? context.LastVerb;
        if(verb is null || (allowedVerb is not null && allowedVerb != verb))
            throw new Exception($"Illegal step: {line.Trim()}");
        context.LastVerb = verb;
        var content = match.Groups["content"].Value;
        var handler = context.GetHandler((Verb) verb, content, out var handlerMatch);
        if(handler is null)
            throw new Exception($"Step does not match any implementation: {line.Trim()}");

        if(context.State is ParseState.ParsingTest)
            context.File.Tests[^1].sentences.Add(new GherkinSentence
            {
                Handler = handler,
                Groups = handlerMatch,
                OriginalSentence = line
            });
        else 
            context.File.CommonSteps.Add(new GherkinSentence
            {
                Handler = handler,
                Groups = handlerMatch,
                OriginalSentence = line
            });
        return true;
    }
}