public class Lote : EntidadBase
{
    public Producto Producto { get; private set; }
    public string NumeroLote { get; private set; }
    public DateOnly? FechaCaducidad { get; private set; }
    public EstadoLote Estado { get; private set; } = EstadoLote.Disponible;

    public Lote(Producto producto, string numeroLote, DateOnly? fechaCaducidad = null)
    {
        ArgumentNullException.ThrowIfNull(producto);
        if (!producto.RequiereControlLote)
        {
            throw new ArgumentException("El producto debe tener habilitado el control de lotes.", nameof(producto));
        }

        Producto = producto;
        NumeroLote = ValidarNumeroLote(numeroLote);
        FechaCaducidad = ValidarFechaCaducidad(fechaCaducidad);
    }

    public bool EstaCaducado(DateOnly fechaReferencia)
    {
        return FechaCaducidad is { } caducidad && fechaReferencia > caducidad;
    }

    public bool EstaDisponible(DateOnly fechaReferencia)
    {
        return Estado == EstadoLote.Disponible && !EstaCaducado(fechaReferencia);
    }

    public void ActualizarFechaCaducidad(DateOnly? fechaCaducidad)
    {
        ValidarQueNoEsteRetirado();
        var caducidadValidada = ValidarFechaCaducidad(fechaCaducidad);
        if (FechaCaducidad == caducidadValidada)
        {
            return;
        }

        FechaCaducidad = caducidadValidada;
        RegistrarModificacion();
    }

    public void Bloquear()
    {
        ValidarQueNoEsteRetirado();
        if (Estado == EstadoLote.Bloqueado)
        {
            return;
        }

        Estado = EstadoLote.Bloqueado;
        RegistrarModificacion();
    }

    public void Desbloquear()
    {
        ValidarQueNoEsteRetirado();
        if (Estado == EstadoLote.Disponible)
        {
            return;
        }

        Estado = EstadoLote.Disponible;
        RegistrarModificacion();
    }

    public void Retirar()
    {
        if (Estado == EstadoLote.Retirado)
        {
            return;
        }

        Estado = EstadoLote.Retirado;
        RegistrarModificacion();
    }

    private static string ValidarNumeroLote(string numeroLote)
    {
        if (string.IsNullOrWhiteSpace(numeroLote))
        {
            throw new ArgumentException("El número de lote es obligatorio.", nameof(numeroLote));
        }

        return numeroLote.Trim();
    }

    private DateOnly? ValidarFechaCaducidad(DateOnly? fechaCaducidad)
    {
        if (Producto.RequiereControlCaducidad && fechaCaducidad is null)
        {
            throw new ArgumentException("El producto requiere una fecha de caducidad.", nameof(fechaCaducidad));
        }

        return fechaCaducidad;
    }

    private void ValidarQueNoEsteRetirado()
    {
        if (Estado == EstadoLote.Retirado)
        {
            throw new InvalidOperationException("El lote está retirado y no admite modificaciones.");
        }
    }
}
