using System.ComponentModel.DataAnnotations;

namespace WebApplication3.Models
{
    public class Autor
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Nacionalidad { get; set; }
        
        [DataType(DataType.Date)]
        public DateTime FechaNacimiento { get; set; }
        public string Biografia { get; set; }
    }
}
