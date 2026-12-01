
using System.ComponentModel.DataAnnotations;

namespace EmployeeManagementAPI.Models
{
    public class Employee
    {
        // Unique employee identifier
        public int EmployeeId { get; set; }

        // Employee first name
        [Required]
        [StringLength(50)]
        public string FirstName { get; set; } = string.Empty;

        // Employee last name
        [Required]
        [StringLength(50)]
        public string LastName { get; set; } = string.Empty;

        // Employee email address
        [Required]
        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; } = string.Empty;

        // Employee department
        [Required]
        [StringLength(50)]
        public string Department { get; set; } = string.Empty;

        // Employee job title
        [Required]
        [StringLength(100)]
        public string JobTitle { get; set; } = string.Empty;

        // Employee hire date
        public DateTime HireDate { get; set; }

        // Employee annual salary
        [Range(0, 999999999)]
        public decimal Salary { get; set; }

        // Employee active status
        public bool IsActive { get; set; } = true;
    }
}
