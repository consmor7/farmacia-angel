// Clase base abstracta para las entidades.
public abstract class EntidadBase
{
    // Propiedades de identificación y fechas.
    public Guid Id { get; private set; } = Guid.NewGuid();

    public DateTimeOffset FechaCreacion { get; private set; }
        = DateTimeOffset.UtcNow;

    public DateTimeOffset? FechaModificacion { get; private set; }

    // Método que registra la fecha de modificación.
    protected void RegistrarModificacion()
    {
        FechaModificacion = DateTimeOffset.UtcNow;
    }
}