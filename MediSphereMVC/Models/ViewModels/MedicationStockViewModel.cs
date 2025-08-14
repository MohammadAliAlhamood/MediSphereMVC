namespace MediSphereMVC.Models.ViewModels
{
    public class MedicationStockViewModel
    {
        public int MedicationId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int StockQuantity { get; set; }
        public DateTime ExpiryDate { get; set; }
        public List<PrescriptionViewModel> Prescriptions { get; set; }
    }
}
