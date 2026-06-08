using System.ComponentModel.DataAnnotations;

namespace WebApplication3.Models
{
    public class Prestamo
    {
        public int Id { get; set; }
        
        [DataType(DataType.Date)]
        public DateTime FechaPrestamo { get; set; }
        
        [DataType(DataType.Date)]
        public DateTime? FechaDevolucion { get; set; }

        public int LibroId { get; set; }
        public Libro Libro { get; set; }

        public int UsuarioId { get; set; }
        public Usuario Usuario { get; set; }
    }
}
