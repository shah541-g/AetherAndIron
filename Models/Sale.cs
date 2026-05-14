using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AetherAndIron.Models
{

    [Table("Sales")]
    public class Sale
    {

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int SaleId { get; set; }


        public int? UserId { get; set; }


        [Required]
        public DateTime SaleDate { get; set; } = DateTime.Now;

        [Required]
        [Column(TypeName = "decimal(10,2)")]
        public decimal TotalAmount { get; set; }

        [MaxLength(500)]
        public string? InvoicePath { get; set; }


        [ForeignKey("UserId")]
        public User? User { get; set; }

        public ICollection<SaleDetail> SaleDetails { get; set; } = new List<SaleDetail>();
    }


    [Table("SaleDetails")]
    public class SaleDetail
    {

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int DetailId { get; set; }


        [Required]
        public int SaleId { get; set; }

        [Required]
        public int ProductId { get; set; }


        [Required]
        public int Quantity { get; set; }

        [Required]
        [Column(TypeName = "decimal(10,2)")]
        public decimal UnitPrice { get; set; }


        [Required]
        [Column(TypeName = "decimal(10,2)")]
        public decimal Subtotal { get; set; }


        [ForeignKey("SaleId")]
        public Sale? Sale { get; set; }

        [ForeignKey("ProductId")]
        public Product? Product { get; set; }
    }
}
