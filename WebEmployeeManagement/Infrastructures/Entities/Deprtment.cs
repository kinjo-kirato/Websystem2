using System.ComponentModel.DataAnnotations;

namespace WebEmployeeManagement.Infrastructures.Entities
{
    public class Department
    {
        [Range(1, 9999, ErrorMessage = "部署IDは1〜9999の範囲で指定してください。")]
        public int DepartmentId { get; set; }

        [Required(ErrorMessage = "部門名を入力してください。")]
        [StringLength(30, ErrorMessage = "部署名は30文字以内で入力してください。")]
        [Display(Name = "部門名")]
        public string DepartmentName { get; set; } = string.Empty;
        public List<Employee> Employees { get; set; } = new List<Employee>();
    }
}