using System.Globalization;

namespace DragoAnt.Extensions.T4.Tests;

public sealed class TransformationBaseTests
{
    [Theory]
    [InlineData("de-DE")]
    [InlineData("sv-SE")]
    [InlineData("tr-TR")]
    public void FormattedTextDoesNotDependOnTheCurrentCulture(string culture)
    {
        var originalCulture = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(culture);

            var write = new EmptyTemplate();
            write.Write("{0} {1}", 10.01, -1);
            Assert.Equal("10.01 -1", write.TransformText());

            var writeLine = new EmptyTemplate();
            writeLine.WriteLine("{0} {1}", 10.01, -1);
            Assert.Equal("10.01 -1" + Environment.NewLine, writeLine.TransformText());
        }
        finally
        {
            CultureInfo.CurrentCulture = originalCulture;
        }
    }

    [Theory]
    [InlineData("\n")]
    [InlineData("\r\n")]
    public void PushIndentIndentsEveryLine(string newLine)
    {
        var template = new EmptyTemplate();
        template.PushIndent("  ");
        template.Write($"a{newLine}b{newLine}");
        template.Write("c");
        template.PopIndent();
        template.Write($"{newLine}d");

        Assert.Equal($"  a{newLine}  b{newLine}  c{newLine}d", template.TransformText());
    }

    private sealed class EmptyTemplate : TransformationBase
    {
        public override string TransformText() => GenerationEnvironment.ToString();
    }
}
