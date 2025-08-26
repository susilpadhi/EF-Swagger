using EF.Dtos;
using EF.Entities;
using EF.Mappers;
using EF.Repositories.Contract;

namespace EF.Services
{
    public class SpecSNoteService
    {
        private readonly ISpecSNoteRepository _repo;
        public SpecSNoteService(ISpecSNoteRepository repo) => _repo = repo;

        public async Task<IEnumerable<SpecSNoteReadDto>> GetAllAsync()
        {
            var items = await _repo.GetAllAsync();
            return items.Select(x => x.ToReadDto());
        }

        public async Task<SpecSNoteReadDto?> GetByIdAsync(Guid id)
        {
            var x = await _repo.GetByIdAsync(id);
            return x?.ToReadDto();
        }

        public async Task<SpecSNoteReadDto> CreateAsync(SpecSNoteDto dto)
        {
            var entity = dto.MapTo();
            await _repo.AddAsync(entity);
            await _repo.SaveChangesAsync();
            return (await _repo.GetByIdAsync(entity.ID))!.ToReadDto();
        }

        public async Task UpdateAsync(SpecSNoteDto dto)
        {
            if (!dto.ID.HasValue) return;
            var entity = await _repo.GetByIdAsync(dto.ID.Value);
            if (entity == null) return;
            dto.MapTo(entity);
            await _repo.UpdateAsync(entity);
            await _repo.SaveChangesAsync();
        }
    }

    public class SNoteVersionService
    {
        private readonly ISNoteVersionRepository _repo;
        public SNoteVersionService(ISNoteVersionRepository repo) => _repo = repo;

        public async Task<IEnumerable<SNoteVersionReadDto>> GetAllAsync()
        {
            var items = await _repo.GetAllAsync();
            return items.Select(x => x.ToReadDto());
        }

        public async Task<SNoteVersionReadDto?> GetByIdAsync(Guid id)
        {
            var x = await _repo.GetByIdAsync(id);
            return x?.ToReadDto();
        }

        public async Task<SNoteVersionReadDto> CreateAsync(SNoteVersionDto dto)
        {
            var entity = dto.MapTo();
            await _repo.AddAsync(entity);
            await _repo.SaveChangesAsync();
            return (await _repo.GetByIdAsync(entity.ID))!.ToReadDto();
        }

        public async Task UpdateAsync(SNoteVersionDto dto)
        {
            if (!dto.ID.HasValue) return;
            var entity = await _repo.GetByIdAsync(dto.ID.Value);
            if (entity == null) return;
            dto.MapTo(entity);
            await _repo.UpdateAsync(entity);
            await _repo.SaveChangesAsync();
        }
    }
}