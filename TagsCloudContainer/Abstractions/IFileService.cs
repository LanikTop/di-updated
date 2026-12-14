namespace TagsCloudContainer.Abstractions;

public interface IFileService
{
    public string[] GetFileWords(string inputFile);
}
