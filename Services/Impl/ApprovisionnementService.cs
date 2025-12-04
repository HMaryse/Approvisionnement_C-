using Data;
using Models;
using Microsoft.EntityFrameworkCore;

namespace Services
{
    public class ApprovisionnementService : IApprovisionnementService
    {
        private readonly ApproDbContext _context;
        private readonly ILogger<ApprovisionnementService> _logger;

        public ApprovisionnementService(ApproDbContext context, ILogger<ApprovisionnementService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public IEnumerable<Approvisionnement> GetAllApprovisionnements()
        {
            try
            {
                return _context.Approvisionnements
                    .Include(a => a.Articles)   
                    .Where(d => d.Statut == true)
                    .OrderByDescending(d => d.DateApprovisionnement)
                    .ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la récupération des approvisionnements.");
                throw;
            }
        }

        public Approvisionnement? GetApprovisionnementById(int id)
        {
            return _context.Approvisionnements
                .Include(a => a.Articles)     
                .FirstOrDefault(a => a.Id == id);
        }

        public void AddApprovisionnement(Approvisionnement approvisionnement)
        {
            _context.Approvisionnements.Add(approvisionnement);
            _context.SaveChanges();
        }
    }
}
