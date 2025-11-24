using System.ComponentModel.DataAnnotations;

public class TaskDto
{
    [Required]
    [StringLength(100)]
    public string Title { get; set; }

    public string Description { get; set; }
}
