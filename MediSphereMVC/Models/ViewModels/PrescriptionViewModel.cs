namespace MediSphereMVC.Models.ViewModels
{
    public class PrescriptionViewModel
    {
        public DateTime DateIssued { get; set; }
        public List<PrescriptionItemViewModel> Items { get; set; }
    }
}
