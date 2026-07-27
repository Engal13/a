using System;
using System.Collections.Generic;
using TechAir_Backend_API.Models.Entities;

namespace TechAir_Backend_API.DTO
{
    public class InvoiceDTO
    {
        public int WorkOrderId { get; set; }
        public DateTime? CompletionDate { get; set; }
        
        public string ClientName { get; set; } = string.Empty;
        public string ClientEmail { get; set; } = string.Empty;
        public string ClientBillingAddress { get; set; } = string.Empty;

        public string AssetSerial { get; set; } = string.Empty;
        public string AssetModel { get; set; } = string.Empty;

        public List<InvoiceLaborItemDTO> LaborItems { get; set; } = new();
        public List<InvoiceSparePartItemDTO> SparePartItems { get; set; } = new();

        public decimal SubtotalLabor { get; set; }
        public decimal SubtotalSpareParts { get; set; }
        
        public decimal GrandTotal => SubtotalLabor + SubtotalSpareParts;
    }

    public class InvoiceLaborItemDTO
    {
        public string TechnicianName { get; set; } = string.Empty;
        public int HoursWorked { get; set; }
        public decimal HourlyRate { get; set; }
        
        public decimal Total => HoursWorked * HourlyRate;
    }

    public class InvoiceSparePartItemDTO
    {
        public string SparePartName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitCost { get; set; }
        
        public decimal Total => Quantity * UnitCost;
    }
}
