using System.Drawing;
using TagsCloudContainer.Abstractions;
using TagsCloudContainer.Models;

namespace TagsCloudContainer.Services;

public class TagCloudSavingService : ITagCloudSavingService
{
    private readonly ITagCloudSaver _tagCloudSaver;

    public TagCloudSavingService(ITagCloudSaver tagCloudSaver)
    {
        _tagCloudSaver = tagCloudSaver;
    }

    public void Save(RectangledWord[] tagCloud, TagCloudSaverSettings settings)
    {
        _tagCloudSaver.Save(tagCloud, settings);
    }

    public Bitmap Render(RectangledWord[] tagCloud, TagCloudSaverSettings settings)
    {
        return _tagCloudSaver.Render(tagCloud, settings);
    }
}
