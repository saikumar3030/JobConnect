using JobConnect.API.Models.Domain;

namespace JobConnect.API.Repositories
{
    public interface IImageRepository
    {
        Task<Image> Upload(Image image);
    }
}
