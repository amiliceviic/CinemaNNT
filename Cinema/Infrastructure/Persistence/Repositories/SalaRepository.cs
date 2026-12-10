using Application.Abstractions;
using Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Persistence.Repositories
{
    public class SalaRepository : Repository<Sala>, ISalaRepository
    {
        public SalaRepository(CinemaDbContext context) : base(context)
        {
        }
    }
}
