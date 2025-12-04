using System;
using System.Collections.Generic;

namespace Models
{
    public class Approvisionnement
    {
        public int Id { get; set; }
        public string Reference { get; set; } = null!;
        public DateTime DateApprovisionnement { get; set; }
        public string Fournisseur { get; set; } = null!;
        public int Quantite { get; set; }
        public int MontantTotal { get; set; }
        public bool Statut { get; set; } // true = reçu, false = en attente

        
        public List<Article> Articles { get; set; } = new List<Article>();
    }
}
