using FluentAssertions;
using NUnit.Framework;
using TagsCloudContainer.Core.Common;

namespace TagsCloudContainer.Tests.Common;

[TestFixture]
public class EnumerableExtensions_Tests
{
    [Test]
    public void NonEmptyOrDefault_NonEmptySequence_ReturnsItems()
    {
        IEnumerable<string> values = ["first", "second"];

        values.NonEmptyOrDefault("fallback").Should().Equal("first", "second");
    }

    [Test]
    public void NonEmptyOrDefault_EmptySequence_ReturnsSingleDefaultValue()
    {
        IEnumerable<int> values = [];

        values.NonEmptyOrDefault(42).Should().Equal(42);
    }

    [Test]
    public void NonEmptyOrDefault_NullSequence_ReturnsSingleDefaultValue()
    {
        IEnumerable<double>? values = null;

        values.NonEmptyOrDefault(1.5).Should().Equal(1.5);
    }
}
