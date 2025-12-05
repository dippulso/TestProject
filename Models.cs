namespace TestProject
{
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    public class Product
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = "";

        [Required]
        public string MeasurementUnit { get; set; } = "";

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal PricePerUnit { get; set; }

        [Required]
        public int Amount { get; set; }

        public bool Processed { get; set; } = false;

        // Navigation
        public List<DetailedGroup> DetailedGroups { get; set; } = new();
    }

    public class Models
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = "";

        // Navigation
        public List<DetailedGroup> DetailedGroups { get; set; } = new();
        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; } = 0m;
    }

    public class DetailedGroup
    {
        [Key]
        public int Id { get; set; }

        // Foreign key to Group
        [Required]
        public int GroupId { get; set; }
        public Models Group { get; set; } = null!;

        // Foreign key to Product
        [Required]
        public int ProductId { get; set; }
        public Product Product { get; set; } = null!;

        [Required]
        public string Name { get; set; } = "";

        [Required]
        public string MeasurementUnit { get; set; } = "";

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal PricePerUnit { get; set; }

        [Required]
        public int Amount { get; set; }

        // Temporary field used during grouping (not mapped to DB)
        [NotMapped]
        public int GroupIndex { get; set; }
    }

}
