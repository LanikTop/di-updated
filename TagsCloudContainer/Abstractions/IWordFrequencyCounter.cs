namespace TagsCloudContainer.Abstractions;

public interface IWordFrequencyCounter
{
    public Dictionary<string, int> CountWordFrequencies(string[] words);
}
