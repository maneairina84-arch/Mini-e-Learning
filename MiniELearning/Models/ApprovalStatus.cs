using System.ComponentModel.DataAnnotations;

namespace MiniELearning.Models;

public enum ApprovalStatus
{
    [Display(Name = "În așteptare")] Pending,
    [Display(Name = "Aprobat")] Approved,
    [Display(Name = "Respins")] Rejected
}