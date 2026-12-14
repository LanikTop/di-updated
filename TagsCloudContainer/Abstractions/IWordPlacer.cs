using TagsCloudContainer.Models;

namespace TagsCloudContainer.Abstractions;

public interface IWordPlacer
{
    public RectangledWord[] PlaceWords(SizedWord[] words, CircularCloudLayouterSettings circularCloudLayouterSettings);
}
