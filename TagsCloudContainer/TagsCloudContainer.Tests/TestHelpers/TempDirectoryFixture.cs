using NUnit.Framework;

namespace TagsCloudContainer.Tests.TestHelpers;

public abstract class TempDirectoryFixture
{
    protected string TempDirectory { get; private set; } = null!;

    protected virtual bool CreateDirectoryOnSetUp => true;

    [SetUp]
    public void BaseSetUp()
    {
        TempDirectory = Path.Combine(Path.GetTempPath(), $"TagsCloudTests_{Guid.NewGuid():N}");
        if (CreateDirectoryOnSetUp)
        {
            Directory.CreateDirectory(TempDirectory);
        }
    }

    [TearDown]
    public void BaseTearDown()
    {
        if (Directory.Exists(TempDirectory))
        {
            Directory.Delete(TempDirectory, recursive: true);
        }
    }
}
