using TagsCloudContainer.Models;

namespace TagsCloudContainer.Abstractions;

public interface ICircularCloudLayouterFactory
{
    ICircularCloudLayouter CreateNewLayouter(CircularCloudLayouterSettings circularCloudLayouterSettings);
}
