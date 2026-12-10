using Application.Abstractions;
using Application.Exceptions;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Filmovi.Commands
{
    public record DeleteFilmCommand(int Id) : IRequest;

    public class DeleteFilmCommandHandler : IRequestHandler<DeleteFilmCommand>
    {
        private readonly IUnitOfWork _uow;

        public DeleteFilmCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task Handle(DeleteFilmCommand request, CancellationToken ct)
        {
            var film = await _uow.Filmovi.GetByIdAsync(request.Id, ct)
                ?? throw new NotFoundException($"Film sa Id {request.Id} ne postoji.");

            if (await _uow.Filmovi.ImaProjekcijaAsync(film.Id, ct))
            {
                throw new ConflictException("Film ima projekcije i ne može da se obriše.");
            }

            _uow.Filmovi.Remove(film);
            await _uow.SaveChangesAsync(ct);
        }
    }
}
