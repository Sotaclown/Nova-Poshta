using System;
using System.Collections.Generic;
using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Https_Nova_Poshta.Data.Entities;

[Table("tblAreas")]
public class AreaEntity
{
    [Key]
    public int Id { get; set; }
    [Required, StringLength(255)]
    public string Ref { get; set; } = null!;
    [Required, StringLength(500)]
    public string Description { get; set; } = null!;
    [Required, StringLength(255)]
    public string AreasCenter { get; set; } = null!;

    public ICollection<CityEntity> Cities { get; set; } = null!;
}