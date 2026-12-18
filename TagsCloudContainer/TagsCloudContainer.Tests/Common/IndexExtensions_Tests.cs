using FluentAssertions;
using NUnit.Framework;
using TagsCloudContainer.Core.Common;
using TagsCloudContainer.Tests.TestHelpers;

namespace TagsCloudContainer.Tests.Common;

[TestFixture]
public class IndexExtensions_Tests
{
    [TestCase("alpha", "alpha-value")]
    [TestCase("ALPHA", "alpha-value")]
    [TestCase("Beta", "beta-value")]
    public void GetRequired_RegisteredKey_ResolvesCaseInsensitively(string key, string expected)
    {
        var index = TestIndex.From(("alpha", "alpha-value"), ("beta", "beta-value"));

        index.GetRequired(key, "strategy").Should().Be(expected);
    }

    [Test]
    public void GetRequired_UnknownKey_ThrowsNotSupportedException()
    {
        var index = TestIndex.From(("alpha", "alpha-value"));

        var act = () => index.GetRequired("missing", "strategy");

        act.Should().Throw<NotSupportedException>().WithMessage("*strategy*missing*");
    }

    [TestCase("notes.txt", "txt")]
    [TestCase("NOTES.TXT", "txt")]
    [TestCase("/tmp/doc.docx", "docx")]
    public void GetByFileExtension_RegisteredExtension_ResolvesCaseInsensitively(string filePath, string expected)
    {
        var index = TestIndex.From((".txt", "txt"), (".docx", "docx"));

        index.GetByFileExtension(filePath, "format").Should().Be(expected);
    }

    [Test]
    public void GetByFileExtension_UnsupportedExtension_ThrowsNotSupportedException()
    {
        var index = TestIndex.From((".txt", "txt"));

        var act = () => index.GetByFileExtension("file.pdf", "format");

        act.Should().Throw<NotSupportedException>().WithMessage("*format*.pdf*");
    }
}
