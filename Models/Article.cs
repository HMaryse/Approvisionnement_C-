namespace Models
{
    public class Article
    {
        public int Id { get; set; }
        public string NomArticle { get; set; } = null!;
        public int Quantite { get; set; }
        public int PrixUnitaire { get; set; }
        public int Montant { get; set; }

        // Optionnel 
        public int ApprovisionnementId { get; set; }
    }
}
