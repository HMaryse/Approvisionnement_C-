
using System.ComponentModel.DataAnnotations;

namespace Models
{
    public class ApprovisionnementCreateViewModel
    {
        [Required]
        public string Reference { get; set; } = null!;

        [Required]
        public string Fournisseur { get; set; } = null!;

        [Required]
        public DateTime DateApprovisionnement { get; set; }

        // Liste d’articles fixes (1 à 3 articles)
        public List<ArticleViewModel> Articles { get; set; } = new List<ArticleViewModel> 
        { 
            new ArticleViewModel() 
        };
    }

    public class ArticleViewModel
    {
        [Required]
        public string NomArticle { get; set; } = null!;
        [Required]
        public int Quantite { get; set; }
        [Required]
        public int PrixUnitaire { get; set; }
        public int Montant => Quantite * PrixUnitaire;
    }
}
