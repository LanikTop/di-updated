using FluentAssertions;
using TagsCloudContainer.FileReaders;
using TagsCloudContainer.Services;
using Xceed.Words.NET;

namespace TagsCloudContainerTests.FileServiceTests;

public class FileServiceTests
{
    private FileService _fileService;
    private string _testFileDir = Path.Combine(TestContext.CurrentContext.WorkDirectory, "TestFiles");

    [OneTimeSetUp]
    public void OneTimeSetup()
    {
        Directory.CreateDirectory(_testFileDir);
        var txtParser = new TxtFileParser();
        var docsParser = new DocsFileParser();
        var compositeParser = new CompositeFileParser([txtParser, docsParser]);
        _fileService = new FileService(compositeParser);
    }

    [OneTimeTearDown]
    public void OneTimeTearDown()
    {
        if (Directory.Exists(_testFileDir))
            Directory.Delete(_testFileDir, true);
    }

    private void CreateTestFileWithContent(string fileName, string[] contentWords)
    {
        var testFilePath = Path.Combine(_testFileDir, fileName);
        File.WriteAllText(testFilePath, string.Join(Environment.NewLine, contentWords));
    }

    private void CreateDocxWithDocX(string fileName, string[] words)
    {
        var testFilePath = Path.Combine(_testFileDir, fileName);
        using (var doc = DocX.Create(testFilePath))
        {
            foreach (var word in words)
            {
                doc.InsertParagraph(word);
            }
            doc.Save();
        }
    }

    [Test]
    public void GetFileWords_ReturnsExpectedLowerWords()
    {
        var inputWords = new[] { "cloud", "tags", "контур", "пельмешки" };
        CreateTestFileWithContent("input.txt", inputWords);

        _fileService.GetFileWords("TestFiles/input.txt").Should().BeEquivalentTo(inputWords);
    }

    [Test]
    public void GetFileWords_WhenInputNotLower_ReturnsExpectedLowerWords()
    {
        var inputWords = new[] { "CloUd", "TAAAAGS", "контур", "пельМЕшки", "ABcАбв" };
        var expectedWords = new[] { "cloud", "taaaags", "контур", "пельмешки", "abcабв" };
        CreateTestFileWithContent("input.txt", inputWords);

        _fileService.GetFileWords("TestFiles/input.txt").Should().BeEquivalentTo(expectedWords);
    }

    [Test]
    public void GetFileWords_WhenFileDoesNotExist_ThrowsException()
    {
        Action act = () => _fileService.GetFileWords("input.txt");

        act.Should().Throw<FileNotFoundException>();
    }

    [Test]
    public void GetFileWords_WhenFileIsEmpty_ReturnsEmptyArray()
    {
        CreateTestFileWithContent("input.txt", []);

        _fileService.GetFileWords("TestFiles/input.txt").Should().BeEmpty();
    }

    [Test]
    public void GetFileWords_WhenDocsFile_ReturnsExpectedLowerWords()
    {
        var inputWords = new[] { "clOud", "tags", "коНтур", "пельмешКИИИи" };
        var expectedWords = new[] { "cloud", "tags", "контур", "пельмешкииии" };
        CreateDocxWithDocX("input.docx", inputWords);
        _fileService.GetFileWords("TestFiles/input.docx").Should().BeEquivalentTo(expectedWords);
    }
}
