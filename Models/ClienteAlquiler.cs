namespace SakilaApp.Models;

public class ClienteAlquiler
{
    public int CustomerId { get; set; }
    public string NombreCompleto { get; set; } = "";
    public string? Email { get; set; }
    public int CantidadAlquileres { get; set; }
}
