namespace GherkinReader.NUnit.Test.steps;

public class GherkinReaderTestContext
{
    public GherkinReader<GherkinReaderTestContext> Reader { get; set; } = null!;
    public Exception? Exception { get; set; }
}