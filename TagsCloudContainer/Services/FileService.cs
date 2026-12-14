using TagsCloudContainer.Abstractions;

namespace TagsCloudContainer.Services;

public class FileService : IFileService
{
    private readonly IFileParser _fileParser;

    public FileService(IFileParser fileParser)
    {
        _fileParser = fileParser;
    }

    public string[] GetFileWords(string inputFile)
    {
        var words = _fileParser.ParseFileWithWords(inputFile);
        return words;
    }
}
