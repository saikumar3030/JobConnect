using AutoMapper;
using JobConnect.API.Models.Domain;
using JobConnect.API.Models.DTO;

namespace JobConnect.API.Mappings
{
    public class AutoMapperProfiles : Profile
    {
        public AutoMapperProfiles()
        {
            CreateMap<Company, CompanyDto>().ReverseMap();
            CreateMap<AddCompanyRequestDto, Company>().ReverseMap();
            CreateMap<UpdateCompanyRequestDto, Company>().ReverseMap();
            CreateMap<AddJobRequestDto, Job>().ReverseMap();
            CreateMap<Job, JobDto>().ReverseMap();
            CreateMap<JobCategory, JobCategoryDto>().ReverseMap();
            CreateMap<UpdateJobRequestDto, Job>().ReverseMap();

        }
    }
}
