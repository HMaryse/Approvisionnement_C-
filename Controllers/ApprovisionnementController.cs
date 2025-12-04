using Microsoft.AspNetCore.Mvc;
using Models;
using Data;
using Microsoft.EntityFrameworkCore;

namespace Controllers
{
    public class ApprovisionnementController : Controller
    {
        private readonly ApproDbContext _context;

        public ApprovisionnementController(ApproDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var approvisionnements = _context.Approvisionnements
                .Include(a => a.Articles)
                .ToList();
            return View(approvisionnements);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new ApprovisionnementCreateViewModel());
        }

        [HttpPost]
        public IActionResult Create(ApprovisionnementCreateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var appro = new Approvisionnement
            {
                Reference = model.Reference,
                Fournisseur = model.Fournisseur,
                DateApprovisionnement = model.DateApprovisionnement,
                Statut = true,
                Quantite = model.Articles.Sum(a => a.Quantite),
                MontantTotal = model.Articles.Sum(a => a.Montant),
                Articles = model.Articles.Select(a => new Article
                {
                    NomArticle = a.NomArticle,
                    Quantite = a.Quantite,
                    PrixUnitaire = a.PrixUnitaire,
                    Montant = a.Montant
                }).ToList()
            };

            _context.Approvisionnements.Add(appro);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}
