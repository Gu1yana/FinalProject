namespace FinalProject.ViewModels
{
    public class SelectableItemVM:BaseVM
    {
        public string? DisplayName { get; set; } 
        public bool IsSelected { get; set; }
        public string? RoleName { get; set; }
    }
}
