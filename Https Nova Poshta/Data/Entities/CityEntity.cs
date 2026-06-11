using System.ComponentModel.DataAnnotations.Schema;

namespace Https_Nova_Poshta.Data.Entities;

public class CityEntity
{
    public int Id { get; set; } 
    public string Ref { get; set; } = null!;
    public string Description { get; set; } = null!;
    [ForeignKey(nameof(Area))]
    public int AreaId { get; set; } // привязка міста до області

    public AreaEntity Area { get; set; } = null!;
}