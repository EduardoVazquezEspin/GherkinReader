using System.Text.RegularExpressions;

namespace GherkinReader.model;

public abstract class Handler;

public abstract class HandlerStringBase : Handler
{
    public required string Sentence { get; init; }
}

public abstract class HandlerRegexBase : Handler
{
    public required Regex SentenceRegex { get; init; }
}

public class HandlerString<TContext> : HandlerStringBase
{
    public required Action<TContext> Handler { get; init; }
}

public class HandlerStringAsync<TContext> : HandlerStringBase
{
    public required Func<TContext, Task> Handler { get; init; }
}

public class HandlerRegex<TContext> : HandlerRegexBase
{
    public required Action<TContext, GroupCollection> Handler { get; init; }
}

public class HandlerRegexAsync<TContext> : HandlerRegexBase
{
    public required Func<TContext, GroupCollection, Task> Handler { get; init; }
}

public class HandlerRegexWithoutMatch<TContext> : HandlerRegexBase
{
    public required Action<TContext> Handler { get; init; }
}

public class HandlerRegexWithoutMatchAsync<TContext> : HandlerRegexBase
{
    public required Func<TContext, Task> Handler { get; init; }
}