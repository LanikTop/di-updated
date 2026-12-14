using Pure.DI;
using System.Diagnostics;
using TagsCloudContainer.Abstractions;
using TagsCloudContainer.FileReaders;
using TagsCloudContainer.Services;

namespace TagsCloudContainer;

public partial class CompositionBase
{
    [Conditional("DI")]
    static void Setup() => DI.Setup("TagsCloudContainer.CompositionBase", CompositionKind.Internal)
        .Bind<IFileParser>(Tag.Unique).To<TxtFileParser, DocsFileParser>()
        .Bind<IFileParser>().To<CompositeFileParser>()
        .Bind<IWordFrequencyCounter>().To<WordFrequencyCounter>()
        .Bind<IFontSizeCalculator>().To<FontSizeCalculator>()
        .Bind<IWordSizeCalculator>().To<WordSizeCalculator>()
        .Bind<IWordPlacer>().To<WordPlacer>()
        .Bind<ICircularCloudLayouterFactory>().To<CircularCloudLayouterFactory>()
        .Bind<ITagCloudSaver>().To<TagCloudSaver>()
        .Bind<IFileService>().To<FileService>()
        .Bind<ITagCloudService>().To<TagCloudService>()
        .Bind<ITagCloudSavingService>().To<TagCloudSavingService>();
}
