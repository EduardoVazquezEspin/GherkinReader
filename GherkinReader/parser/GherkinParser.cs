using System.Text.RegularExpressions;
using GherkinReader.model;

namespace GherkinReader.parser;

internal enum ParseState
{
    ParsingTitle,
    ParsingDescription,
    ParsingTags,
    ParsingBackground,
    ParsingTest,
    Idle
}

internal class GherkinParser<TContext>(
    List<Handler> givenHandlers, 
    List<Handler> whenHandlers, 
    List<Handler> thenHandlers
) where TContext : new()
{
    public ParseState State = ParseState.ParsingTitle;
    public Verb? LastVerb = null;
    public List<string> Tags = new();
    public readonly GherkinFile<TContext> File = new GherkinFile<TContext>
    {
        Tests = new(),
        Description = new (),
        CommonTags = new ()
    };
    private readonly Dictionary<ParseState, IParser<TContext>[]> _parsers = new()
    {
        {ParseState.ParsingTitle, [new ParseFeatureTitle<TContext>()]},
        {ParseState.ParsingDescription, [
            new ParseTags<TContext>(),
            new ParseBackground<TContext>(),
            new ParseTest<TContext>(),
            new ParseDescription<TContext>()]},
        {ParseState.ParsingTags, [
            new ParseTags<TContext>(),
            new ParseBackground<TContext>(),
            new ParseTest<TContext>()]},
        {ParseState.ParsingBackground, [
            new StopParsing<TContext>(),
            new ParseTags<TContext>(),
            new ParseTest<TContext>(),
            new ParseVerb<TContext>(Verb.Given)]},
        {ParseState.ParsingTest, [
            new StopParsing<TContext>(),
            new ParseTags<TContext>(),
            new ParseTest<TContext>(),
            new ParseVerb<TContext>()]},
        {ParseState.Idle, [
            new StopParsing<TContext>(),
            new ParseTags<TContext>(),
            new ParseTest<TContext>()]}
    };

    private readonly Regex _skipTag = new ("^skip$", RegexOptions.IgnoreCase);
    
    private void RemapSkipTag()
    {
        foreach (var test in File.Tests)
        {
            for (var i = 0; i < test.tags.Count; i++)
            {
                var match = _skipTag.Match(test.tags[i]);
                if (!match.Success) continue;
                test.skip = "";
                test.tags.RemoveAt(i--);
            }
        }
    }

    public GherkinFile<TContext> Parse(string[] file)
    {
        foreach (var line in file)
        {
            _parsers.TryGetValue(State, out var handlers);
            var hasBeenParsed = false;
            for (var handlerIndex = 0; !hasBeenParsed && handlerIndex < handlers!.Length; handlerIndex++)
                hasBeenParsed = handlers[handlerIndex].Parse(line, this);
            if(!hasBeenParsed)
                throw new Exception($"Sentence did not match any pattern: {line.Trim()}");
        }

        RemapSkipTag();
        
        return File;
    }
    
    public Handler? GetHandler(Verb verb, string line, out GroupCollection? match)
    {
        match = null;
        List<Handler> setToSearch = verb switch
        {
            Verb.Given => givenHandlers,
            Verb.When => whenHandlers,
            // ReSharper disable once PatternIsRedundant
            Verb.Then or _ => thenHandlers
        };

        foreach (var handler in setToSearch)
        {
            if (handler is HandlerStringBase handlerString)
            {
                if (string.Compare(handlerString.Sentence, line.Trim(), StringComparison.CurrentCultureIgnoreCase) == 0)
                    return handler;
                continue;
            }

            var regex = ((handler as HandlerRegexBase)!).SentenceRegex;
            var localMatch = regex.Match(line.Trim());
            if (localMatch.Success)
            {
                match = localMatch.Groups;
                return handler;
            }
        }

        return null;
    }
    
    public Verb? GetVerb(string str)
    {
        if (string.Compare(str, "Given", StringComparison.CurrentCultureIgnoreCase) == 0)
            return Verb.Given;
        if (string.Compare(str, "When", StringComparison.CurrentCultureIgnoreCase) == 0)
            return Verb.When;
        if (string.Compare(str, "Then", StringComparison.CurrentCultureIgnoreCase) == 0)
            return Verb.Then;
        return null;
    }
}