using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using JobConnect.API.CustomActionFilters;
using JobConnect.API.Models.Domain;
using JobConnect.API.Models.DTO;
using JobConnect.API.Repositories;

namespace JobConnect.API.Controllers
{
    // api/Jobs
    [Route("api/[controller]")]
    [ApiController]
    public class JobsController : ControllerBase
    {
        private readonly IMapper mapper;
        private readonly IJobRepository JobRepository;

        public JobsController(IMapper mapper, IJobRepository JobRepository)
        {
            this.mapper = mapper;
            this.JobRepository = JobRepository;
        }


        // CREATE Job
        // POST: /api/Jobs
        [Authorize(Roles = "Reader,Writer")]
        [HttpPost]
        [ValidateModel]
        public async Task<IActionResult> Create([FromBody] AddJobRequestDto addJobRequestDto)
        {
            var JobModel = mapper.Map<Job>(addJobRequestDto);
            await JobRepository.CreateJobAsync(JobModel);

            return Ok(mapper.Map<JobDto>(JobModel));
        }


        // GET Jobs
        // GET: /api/Jobs?filterOn=Name&filterQuery=Track&sortBy=Name&isAscending=true&pageNumber=1&pageSize=10
        [Authorize(Roles = "Reader,Writer")]
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] string? filterOn, [FromQuery] string? filterQuery,
        [FromQuery] string? sortBy, [FromQuery] bool? isAscending,
        [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 30)
        {
            var JobsModel = await JobRepository.GetAllJobAsync(filterOn, filterQuery, sortBy,
                    isAscending ?? true, pageNumber, pageSize);

            return Ok(mapper.Map<List<JobDto>>(JobsModel));
        }


        // Get Job By Id
        // GET: /api/Jobs/{id}
        [Authorize(Roles = "Reader,Writer")]
        [HttpGet]
        [Route("{id:Guid}")]
        public async Task<IActionResult> GetById([FromRoute] Guid id)
        {
            var JobModel = await JobRepository.GetJobByIdAsync(id);

            if (JobModel == null)
            {
                return NotFound();
            }

            return Ok(mapper.Map<JobDto>(JobModel));
        }

        // Update Job By Id
        // PUT: /api/Jobs/{id}
        [Authorize(Roles = "Reader,Writer")]
        [HttpPut]
        [Route("{id:Guid}")]
        [ValidateModel]
        public async Task<IActionResult> Update([FromRoute] Guid id, UpdateJobRequestDto updateJobRequestDto)
        {
            var JobModel = mapper.Map<Job>(updateJobRequestDto);
            JobModel = await JobRepository.UpdateJobAsync(id, JobModel);

            if (JobModel == null)
            {
                return NotFound();
            }

            return Ok(mapper.Map<JobDto>(JobModel));
        }


        // Delete a Job By Id
        // DELETE: /api/Jobs/{id}
        [Authorize(Roles = "Reader,Writer")]
        [HttpDelete]
        [Route("{id:Guid}")]
        public async Task<IActionResult> Delete([FromRoute] Guid id)
        {
            var deletedJobModel = await JobRepository.DeleteJobAsync(id);

            if (deletedJobModel == null)
            {
                return NotFound();
            }

            return Ok(mapper.Map<JobDto>(deletedJobModel));
        }


    }
}
