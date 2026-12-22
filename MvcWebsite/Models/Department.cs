using System.ComponentModel.DataAnnotations;

namespace MvcWebsite.Models;

public class Department
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Please enter a department name.")]
    [StringLength(50)]
    [Display(Name = "Department name")]
    public string DepartmentName { get; set; } = "";

    [Required(ErrorMessage = "Please enter the manager's name.")]
    [StringLength(50)]
    [Display(Name = "Manager")]
    public string ManagerName { get; set; } = "";
}
