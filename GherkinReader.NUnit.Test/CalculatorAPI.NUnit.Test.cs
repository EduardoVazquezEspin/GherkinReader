using GherkinReader.model;
using GherkinReader.NUnit.Test.steps;

namespace GherkinReader.NUnit.Test;

[TestFixture]
public class CalculatorApiTests
{
    private const string FilePath = "/resources/calculator.postfix.gherkin";
    
    [Test, Category("Gherkin")]
    public void GherkinCompiles()
    {
        var reader = new CalculatorPostFixSteps();
        reader.LoadFile(FilePath);
        Assert.Pass();
    }

    [TestCaseSource(
        typeof(GherkinReaderNUnit<CalculatorPostFixSteps>), 
        nameof(GherkinReaderNUnit<>.YieldTests),
        // ReSharper disable once UseCollectionExpression
        new object[] {FilePath},
        Category = "Gherkin")
    ]
    public async Task Testing(GherkinTest<CalculatorPostFixTestContext> test)
    {
        await test.Run();
        Assert.Pass();
    }
}