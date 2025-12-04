using Models;

namespace Services
{
    
   public interface IApprovisionnementService
    {
        IEnumerable<Approvisionnement> GetAllApprovisionnements();
        Approvisionnement? GetApprovisionnementById(int id);
        void AddApprovisionnement(Approvisionnement approvisionnement);
    }
}