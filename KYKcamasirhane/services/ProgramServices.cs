using System.Collections.Generic;
using KYKcamasirhane.Models;
using KYKcamasirhane.Repositories;

namespace KYKcamasirhane.Services
{
    public class ProgramService
    {
        private readonly ProgramRepository _programRepo = new ProgramRepository();

        public List<ProgramTuru> TumunuGetir()
        {
            return _programRepo.TumunuGetir();
        }
    }
}
