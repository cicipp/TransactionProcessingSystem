using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using TPS.Domain.Entities;
using TPS.Domain.Interfaces;
using TPS.API.DTOs;

namespace TPS.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IRepository<User> _repository;
        private readonly IMapper _mapper;

        public UsersController(IRepository<User> repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(_mapper.Map<IEnumerable<UserDto>>(await _repository.GetAllAsync()));

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            var user = await _repository.GetByIdAsync(id);
            return user == null ? NotFound() : Ok(_mapper.Map<UserDto>(user));
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateUserDto dto)
        {
            var user = _mapper.Map<User>(dto);
            await _repository.AddAsync(user);
            await _repository.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = user.Id }, _mapper.Map<UserDto>(user));
        }

        [HttpPost("{id}")]
        public async Task<IActionResult> Update(string id, CreateUserDto dto)
        {
            var user = await _repository.GetByIdAsync(id);
            if (user == null) return NotFound();

            _mapper.Map(dto, user);
            user.Id = id;
            _repository.Update(user);
            await _repository.SaveChangesAsync();
            return Ok(_mapper.Map<UserDto>(user));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var user = await _repository.GetByIdAsync(id);
            if (user == null) return NotFound();

            _repository.Delete(user);
            await _repository.SaveChangesAsync();
            return NoContent();
        }
    }
}