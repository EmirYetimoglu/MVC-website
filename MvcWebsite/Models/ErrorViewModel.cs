namespace MvcWebsite.Models;

public class ErrorViewModel
{
    public string? RequestId { get; set; }

    public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
}

public class HomeViewModel
{
    public int Departments { get; set; }
    public int Volunteers { get; set; }
    public int Cars { get; set; }
    public int InventoryItems { get; set; }
    public int JobApplications { get; set; }
}
