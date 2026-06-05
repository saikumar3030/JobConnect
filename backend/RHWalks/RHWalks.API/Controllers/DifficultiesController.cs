using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using JobConnect.API.Models.DTO;
using JobConnect.API.Repositories;

namespace JobConnect.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DifficultiesController : ControllerBase
    {
        private readonly IJobCategoryRepository JobCategoryRepository;
        private readonly IMapper mapper;

        public DifficultiesController(IJobCategoryRepository JobCategoryRepository, IMapper mapper)
        {
            this.JobCategoryRepository = JobCategoryRepository;
            this.mapper = mapper;
        }

        // GET: /api/difficulties
        [HttpGet]
        public async Task<IActionResult> GetAllDifficulties()
        {
            var difficultiesDomain = await JobCategoryRepository.GetAllAsync();

            // Map Domain to DTO using AutoMapper
            var difficultiesDTO = mapper.Map<List<JobCategoryDto>>(difficultiesDomain);

            return Ok(difficultiesDTO);
        }
    }
}

