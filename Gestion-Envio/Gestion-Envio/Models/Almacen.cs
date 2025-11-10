using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Gestion_Envio.Models;

[Table("Almacen")]
public partial class Almacen
{
    [Key]
    [Column("Almacen_ID")]
    public int AlmacenId { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string Nombre { get; set; } = null!;

    [StringLength(300)]
    [Unicode(false)]
    public string? Direccion { get; set; }

    [Column("Capacidad_Peso", TypeName = "decimal(10, 2)")]
    public decimal? CapacidadPeso { get; set; }

    [Column("Capacidad_Volumen", TypeName = "decimal(10, 2)")]
    public decimal? CapacidadVolumen { get; set; }

    [Column("Fecha_Registro")]
    public DateOnly FechaRegistro { get; set; }

    [Column(TypeName = "decimal(5, 2)")]
    public decimal? Temperatura { get; set; }

    [Column(TypeName = "decimal(5, 2)")]
    public decimal? Humedad { get; set; }
}
