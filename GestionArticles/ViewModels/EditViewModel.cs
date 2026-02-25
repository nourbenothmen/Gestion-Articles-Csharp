namespace GestionArticles.ViewModels
{
    public class EditViewModel : CreateViewModel
    {
        public new int ProductId { get; set; }
        public required string ExistingImagePath { get; set; }
    }
}
