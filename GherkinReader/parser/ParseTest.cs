using System.Text.RegularExpressions;
using GherkinReader.model;

namespace GherkinReader.parser;

internal class ParseTest<TContext> : IParser<TContext> where TContext : new()
{
    private readonly Regex _testTitleRegex = new(@"^\s*Scenario:\s*(?<title>.*)\s*$", RegexOptions.IgnoreCase);
    public bool Parse(string line, GherkinParser<TContext> context)
    {
        var match = _testTitleRegex.Match(line);
        if (!match.Success)
            return false;
        
        context.LastVerb = null;
        var title = match.Groups["title"].Value;
        context.State = ParseState.ParsingTest;
        var test = new GherkinTest<TContext>
        {
            title = title,
            sentences = new(),
            tags = [.. context.File.CommonTags, .. context.Tags]
        };
        context.Tags = new();
        
        // ReSharper disable once ConditionalAccessQualifierIsNonNullableAccordingToAPIContract
        context.File.CommonSteps?.ForEach(test.sentences.Add);
        context.File.Tests.Add(test);
        return true;
    }
}