// Clase que representa una categoría de productos.
public class Categoria : EntidadBase
{
    // Propiedades de la categoría.
    public string Nombre { get; private set; }
    public string? Descripcion { get; private set; }
    public bool Activo { get; private set; } = true;

    //Constructor 
    public Categoria(string nombre, string? descripcion = null)
    {
        Nombre = ValidarNombre(nombre);
        Descripcion = descripcion;
    }

    //Métodos 
    private static string ValidarNombre(string nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre))
        {
            throw new ArgumentException(
                "El nombre de la categoría no puede ser nulo o vacío.",
                nameof(nombre)
            );
        }

        return nombre.Trim();
    }
    // Método que edita el nombre o descripcion de la categoría.
    public void Editar(string nombre, string? descripcion)
    {
        Nombre = ValidarNombre(nombre);
        Descripcion = descripcion;
        RegistrarModificacion();
    }

    // Método que desactiva la categoría.
    public void Desactivar()
    {
        Activo = false;
        RegistrarModificacion();
    }
    // Método que activa la categoría.
    public void Activar()
    {
        Activo = true;
        RegistrarModificacion();
    }


}

