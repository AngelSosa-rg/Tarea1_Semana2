using System.ComponentModel.DataAnnotations;

namespace Tarea1_Semana2.Models
{
    public class ClienteModel
    {
        [Key]
        public int ClienteId { get; set; }

        [Required(ErrorMessage = "Debe ingresar el nombre del cliente")]
        [Display(Name = "Nombre Completo")]
        [StringLength(80, MinimumLength = 3,
            ErrorMessage = "El nombre debe tener entre 3 y 80 caracteres")]
        public string NombreCompleto { get; set; }

        [Required(ErrorMessage = "Debe ingresar la cédula")]
        [StringLength(10, MinimumLength = 10,
            ErrorMessage = "La cédula debe tener 10 dígitos")]
        public string Cedula { get; set; }

        [Required(ErrorMessage = "Debe ingresar el teléfono")]
        [Phone(ErrorMessage = "Número de teléfono inválido")]
        [StringLength(10, MinimumLength = 7,
            ErrorMessage = "El teléfono debe tener entre 7 y 10 números")]
        public string Telefono { get; set; }

        [Required(ErrorMessage = "Debe ingresar el correo")]
        [EmailAddress(ErrorMessage = "Correo electrónico no válido")]
        [StringLength(100)]
        public string Email { get; set; }

        [Required(ErrorMessage = "Debe ingresar la dirección")]
        [StringLength(150,
            ErrorMessage = "La dirección no debe superar los 150 caracteres")]
        public string Direccion { get; set; }

        [Display(Name = "Ciudad")]
        [StringLength(50)]
        public string Ciudad { get; set; }

        [Display(Name = "Fecha de Registro")]
        public DateTime FechaRegistro { get; set; } = DateTime.Now;
    }
}
