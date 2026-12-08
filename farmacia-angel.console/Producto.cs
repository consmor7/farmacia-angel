// Clase que representa un producto.
public class Producto : EntidadBase
{
    // Información comercial.
    public string Nombre { get; private set; }
    public string? NombreGenerico { get; private set; }
    public string? Descripcion { get; private set; }
    public string SKU { get; private set; }
    public string? CodigoBarras { get; private set; }

    // Relaciones entre entidades.
    public Laboratorio? Laboratorio { get; private set; }
    public Categoria Categoria { get; private set; }

    // Información farmacéutica.
    public string? Concentracion { get; private set; }
    public string? FormaFarmaceutica { get; private set; }
    public string? Presentacion { get; private set; }
    public bool RequiereControlLote { get; private set; }
    public bool RequiereControlCaducidad { get; private set; }

    // Información financiera.
    public decimal PrecioVenta { get; private set; }
    public decimal CostoReferencia { get; private set; }
    //Propiedades calculadas
    public decimal UtilidadUnitaria => PrecioVenta - CostoReferencia;
    public decimal? MargenBruto
    {
        get
        {
            if (PrecioVenta == 0m)
            {
                return null;
            }

            try
            {
                return (UtilidadUnitaria / PrecioVenta) * 100m;
            }
            catch (OverflowException)
            {
                return null;
            }
        }
    }

    // Administración.
    public bool Activo { get; private set; } = true;

    // Existencias temporales hasta implementar la entidad Existencia.
    public int Cantidad { get; private set; }

    // Constructor que inicializa el producto.
    public Producto(
        string nombre,
        string sku,
        decimal precioVenta,
        decimal costoReferencia,
        Categoria categoria,
        Laboratorio? laboratorio = null,
        int cantidad = 0)
    {
        ArgumentNullException.ThrowIfNull(categoria);

        Nombre = ValidarNombre(nombre);
        SKU = ValidarSKU(sku);
        PrecioVenta = ValidarMonto(precioVenta, nameof(precioVenta));
        CostoReferencia = ValidarMonto(costoReferencia, nameof(costoReferencia));
        Categoria = categoria;
        Laboratorio = laboratorio;
        Cantidad = ValidarCantidad(cantidad);
    }
    //Metodos de validacion de datos 
    private static string ValidarNombre(string nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre))
        {
            throw new ArgumentException(
                "El nombre del producto no puede ser nulo, vacío ni contener solo espacios en blanco.",
                nameof(nombre));
        }

        return nombre.Trim();
    }
    
    private static string ValidarSKU(string sku)
    {
        if (string.IsNullOrWhiteSpace(sku))
        {
            throw new ArgumentException(
                "El SKU del producto no puede ser nulo, vacío ni contener solo espacios en blanco.",
                nameof(sku));
        }

        return sku.Trim().ToUpperInvariant();
    }

    private static decimal ValidarMonto(decimal monto, string nombreParametro)
    {
        if (monto < 0)
        {
            throw new ArgumentOutOfRangeException(
                nombreParametro, monto, "El monto debe ser mayor o igual a cero.");
        }

        return monto;
    }

    private static int ValidarCantidad(int cantidad)
    {
        if (cantidad < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(cantidad), cantidad, "La cantidad debe ser mayor o igual a cero.");
        }

        return cantidad;
    }

    private static string? NormalizarTextoOpcional(string? texto)
    {
        return string.IsNullOrWhiteSpace(texto) ? null : texto.Trim();
    }
    //Metodos para editar la informacion del producto
    public void EditarInformacion(
        string nombre,
        string sku,
        string? nombreGenerico,
        string? descripcion,
        string? codigoBarras)
    {
        var nombreNormalizado = ValidarNombre(nombre);
        var skuNormalizado = ValidarSKU(sku);
        var nombreGenericoNormalizado = NormalizarTextoOpcional(nombreGenerico);
        var descripcionNormalizada = NormalizarTextoOpcional(descripcion);
        var codigoBarrasNormalizado = NormalizarTextoOpcional(codigoBarras);

        if (Nombre == nombreNormalizado &&
            SKU == skuNormalizado &&
            NombreGenerico == nombreGenericoNormalizado &&
            Descripcion == descripcionNormalizada &&
            CodigoBarras == codigoBarrasNormalizado)
        {
            return;
        }

        Nombre = nombreNormalizado;
        SKU = skuNormalizado;
        NombreGenerico = nombreGenericoNormalizado;
        Descripcion = descripcionNormalizada;
        CodigoBarras = codigoBarrasNormalizado;
        RegistrarModificacion();
    }

    public void EditarInformacionFarmaceutica(
        string? concentracion,
        string? formaFarmaceutica,
        string? presentacion)
    {
        var concentracionNormalizada = NormalizarTextoOpcional(concentracion);
        var formaFarmaceuticaNormalizada = NormalizarTextoOpcional(formaFarmaceutica);
        var presentacionNormalizada = NormalizarTextoOpcional(presentacion);

        if (Concentracion == concentracionNormalizada &&
            FormaFarmaceutica == formaFarmaceuticaNormalizada &&
            Presentacion == presentacionNormalizada)
        {
            return;
        }

        Concentracion = concentracionNormalizada;
        FormaFarmaceutica = formaFarmaceuticaNormalizada;
        Presentacion = presentacionNormalizada;
        RegistrarModificacion();
    }

    public void CambiarCategoria(Categoria categoria)
    {
        ArgumentNullException.ThrowIfNull(categoria);

        if (ReferenceEquals(Categoria, categoria))
        {
            return;
        }

        Categoria = categoria;
        RegistrarModificacion();
    }

    public void CambiarLaboratorio(Laboratorio? laboratorio)
    {
        if (ReferenceEquals(Laboratorio, laboratorio))
        {
            return;
        }

        Laboratorio = laboratorio;
        RegistrarModificacion();
    }

    public void ActualizarPrecio(decimal precioVenta)
    {
        var precioValidado = ValidarMonto(precioVenta, nameof(precioVenta));

        if (PrecioVenta == precioValidado)
        {
            return;
        }

        PrecioVenta = precioValidado;
        RegistrarModificacion();
    }

    public void ActualizarCosto(decimal costoReferencia)
    {
        var costoValidado = ValidarMonto(costoReferencia, nameof(costoReferencia));

        if (CostoReferencia == costoValidado)
        {
            return;
        }

        CostoReferencia = costoValidado;
        RegistrarModificacion();
    }

    public void ConfigurarControlInventario(bool requiereControlLote, bool requiereControlCaducidad)
    {
        if (requiereControlCaducidad && !requiereControlLote)
        {
            throw new ArgumentException(
                "El control de caducidad requiere que el control de lote esté activado.",
                nameof(requiereControlLote));
        }

        if (RequiereControlLote == requiereControlLote &&
            RequiereControlCaducidad == requiereControlCaducidad)
        {
            return;
        }

        RequiereControlLote = requiereControlLote;
        RequiereControlCaducidad = requiereControlCaducidad;
        RegistrarModificacion();
    }

    public void AgregarStock(int cantidad)
    {
        if (cantidad <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(cantidad), cantidad, "La cantidad de stock que se agrega debe ser mayor que cero.");
        }

        var nuevaCantidad = checked(Cantidad + cantidad);
        Cantidad = nuevaCantidad;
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
}
