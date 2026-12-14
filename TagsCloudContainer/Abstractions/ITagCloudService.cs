using TagsCloudContainer.Models;

namespace TagsCloudContainer.Abstractions;

public interface ITagCloudService
{
    public RectangledWord[] GetTagCloudWordRectangles(string[] words, TagCloudSettings settings);
}
