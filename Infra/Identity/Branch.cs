namespace Rara.Loyalty.Infra.Identity;

public class Branch
{
    public Guid Id { get; set; }

    public string Name { get; set; }

    public string Address { get; set; }

    public string? CreatedBy { get; set; }
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
