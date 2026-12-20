using AutoMapper;
using WebApi;

namespace WebApi.Tests.Fixtures;

public sealed class MapperFixture
{
    public IMapper Mapper { get; }

    public MapperFixture()
    {
        var configuration = new MapperConfiguration(config => config.AddProfile<UserMappingProfile>());
        Mapper = configuration.CreateMapper();
    }
}
