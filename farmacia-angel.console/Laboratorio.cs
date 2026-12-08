// Clase Laboratorio que hereda de EntidadBase.
public class Laboratorio : EntidadBase
{

    // Propiedades del laboratorio.
    public string Nombre { get; private set; }
    public bool Activo { get; private set; } = true;

    // Constructor que valida y asigna el nombre.
    public Laboratorio(string nombre)
    {
        Nombre = ValidarNombre(nombre);
       
    }
    // Método privado que valida el nombre.
    private static string ValidarNombre(string nombre)
{
    if (string.IsNullOrWhiteSpace(nombre))
    {
        throw new ArgumentException(
            "El nombre del laboratorio no puede ser nulo o vacío.",
            nameof(nombre)
        );
    }

    return nombre.Trim();
}
    // Método que edita el nombre del laboratorio.
    public void EditarNombre(string nombre)
{
    Nombre = ValidarNombre(nombre);
    RegistrarModificacion();
}
    // Método que desactiva el laboratorio.
    public void Desactivar()
    {
        Activo = false;
        RegistrarModificacion();
    }
    // Método que activa el laboratorio.
    public void Activar()
    {
        Activo = true;
        RegistrarModificacion();
    } 
}