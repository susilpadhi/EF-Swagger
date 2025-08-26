using EF.Data;
using EF.Entities;
using EF.Repositories.Contract;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using System;

namespace EF.Repositories.Implementation
{
    public class SNoteVersionRepository : GenericRepository<SNoteVersion>, ISNoteVersionRepository
    {
        public SNoteVersionRepository(AppDbContext context) : base(context) { }
    }
}