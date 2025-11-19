using System;

namespace RestauranteAPI.Models
{
    public class Turno
    {
        public int Id { get; set; }
        public int IdEmpleado { get; set; }
        public DateTime Fecha_inicio { get; set; }
        public DateTime Fecha_fin { get; set; }
    }
}