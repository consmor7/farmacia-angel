public class Almacen : EntidadBase
{
    public string CodigoAlmacen { get; private set; }
    public string Nombre { get; private set; }
    public string? Ubicacion { get; private set; }
    public bool Activo { get; private set; } = true;

    public Almacen(string codigoAlmacen, string nombre, string? ubicacion = null)
    {
        CodigoAlmacen = ValidarCodigo(codigoAlmacen);
        Nombre = ValidarNombre(nombre);
        Ubicacion = NormalizarUbicacion(ubicacion);
    }

    public void EditarInformacion(string codigoAlmacen, string nombre, string? ubicacion)
    {
        var codigoNormalizado = ValidarCodigo(codigoAlmacen);
        var nombreNormalizado = ValidarNombre(nombre);
        var ubicacionNormalizada = NormalizarUbicacion(ubicacion);

        if (CodigoAlmacen == codigoNormalizado && Nombre == nombreNormalizado && Ubicacion == ubicacionNormalizada)
        {
            return;
        }

        CodigoAlmacen = codigoNormalizado;
        Nombre = nombreNormalizado;
        Ubicacion = ubicacionNormalizada;
        RegistrarModificacion();
    }

    public void Activar()
    {
        if (Activo)
        {
            return;
        }

        Activo = true;
        RegistrarModificacion();
    }

    public void Desactivar()
    {
        if (!Activo)
        {
            return;
        }

        Activo = false;
        RegistrarModificacion();
    }

    private static string ValidarCodigo(string codigoAlmacen)
    {
        if (string.IsNullOrWhiteSpace(codigoAlmacen))
        {
            throw new ArgumentException("El código del almacén es obligatorio.", nameof(codigoAlmacen));
        }

        return codigoAlmacen.Trim().ToUpperInvariant();
    }

    private static string ValidarNombre(string nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre))
        {
            throw new ArgumentException("El nombre del almacén es obligatorio.", nameof(nombre));
        }

        return nombre.Trim();
    }

    private static string? NormalizarUbicacion(string? ubicacion)
    {
        return string.IsNullOrWhiteSpace(ubicacion) ? null : ubicacion.Trim();
    }
}
