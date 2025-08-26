using EF.Data;
using EF.Entities;
using EF.Repositories.Contract;
using Microsoft.EntityFrameworkCore.Query;
using System;

namespace EF.Repositories.Implementation
{
    public class SpecSNoteRepository : GenericRepository<SpecSNote>, ISpecSNoteRepository
    {
        public SpecSNoteRepository(AppDbContext context) : base(context) { }
    }
}