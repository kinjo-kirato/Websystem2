using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebEmployeeManagement.Infrastructures.Entities
{
    public class Employee
    {
        [Range(1, 9999, ErrorMessage = "社員IDは1〜9999の範囲で指定してください。")]
        public int EmployeeId { get; set; }

        [Required(ErrorMessage = "社員名を入力してください。")]
        [StringLength(30, ErrorMessage = "社員名は30文字以内で入力してください。")]
        [Display(Name = "社員名")]
        public string EmployeeName { get; set; } = string.Empty;

        [Required(ErrorMessage = "部門を選択してください。")]
        [Range(1, 9999, ErrorMessage = "部署IDは1〜9999の範囲で指定してください。")]
        [Display(Name = "部門")]
        public int DepartmentId { get; set; }

        [ForeignKey("DepartmentId")]
        public Department? Department { get; set; }
    }
}