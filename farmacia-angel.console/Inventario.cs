public class Inventario
{
    private readonly List<Producto> productos = new();
    private readonly List<Almacen> almacenes = new();
    private readonly List<Lote> lotes = new();

    public bool AgregarProducto(Producto producto)
    {
        ArgumentNullException.ThrowIfNull(producto);

        if (productos.Any(registrado => registrado.Id == producto.Id || registrado.SKU == producto.SKU))
        {
            return false;
        }

        productos.Add(producto);
        return true;
    }

    public Producto? BuscarProducto(Guid idProducto)
    {
        return productos.FirstOrDefault(producto => producto.Id == idProducto);
    }

    public Producto? BuscarProductoPorSKU(string sku)
    {
        var skuNormalizado = NormalizarSKU(sku);
        return productos.FirstOrDefault(producto => producto.SKU == skuNormalizado);
    }

    public IReadOnlyList<Producto> ObtenerProductos(bool incluirInactivos = false)
    {
        return productos.Where(producto => incluirInactivos || producto.Activo).ToArray();
    }

    public bool EditarProducto(
        Guid idProducto,
        string nombre,
        string sku,
        string? nombreGenerico,
        string? descripcion,
        string? codigoBarras)
    {
        var producto = BuscarProducto(idProducto);
        if (producto is null)
        {
            return false;
        }

        var skuNormalizado = NormalizarSKU(sku);
        if (productos.Any(registrado => registrado.Id != idProducto && registrado.SKU == skuNormalizado))
        {
            return false;
        }

        producto.EditarInformacion(nombre, skuNormalizado, nombreGenerico, descripcion, codigoBarras);
        return true;
    }

    public bool EditarInformacionFarmaceutica(
        Guid idProducto,
        string? concentracion,
        string? formaFarmaceutica,
        string? presentacion)
    {
        var producto = BuscarProducto(idProducto);
        if (producto is null)
        {
            return false;
        }

        producto.EditarInformacionFarmaceutica(concentracion, formaFarmaceutica, presentacion);
        return true;
    }

    public bool CambiarCategoria(Guid idProducto, Categoria categoria)
    {
        var producto = BuscarProducto(idProducto);
        if (producto is null)
        {
            return false;
        }

        producto.CambiarCategoria(categoria);
        return true;
    }

    public bool CambiarLaboratorio(Guid idProducto, Laboratorio? laboratorio)
    {
        var producto = BuscarProducto(idProducto);
        if (producto is null)
        {
            return false;
        }

        producto.CambiarLaboratorio(laboratorio);
        return true;
    }

    public bool ActualizarPrecio(Guid idProducto, decimal precioVenta)
    {
        var producto = BuscarProducto(idProducto);
        if (producto is null)
        {
            return false;
        }

        producto.ActualizarPrecio(precioVenta);
        return true;
    }

    public bool ActualizarCosto(Guid idProducto, decimal costoReferencia)
    {
        var producto = BuscarProducto(idProducto);
        if (producto is null)
        {
            return false;
        }

        producto.ActualizarCosto(costoReferencia);
        return true;
    }

    public bool ConfigurarControlInventario(
        Guid idProducto,
        bool requiereControlLote,
        bool requiereControlCaducidad)
    {
        var producto = BuscarProducto(idProducto);
        if (producto is null)
        {
            return false;
        }

        if (!requiereControlLote && !requiereControlCaducidad && lotes.Any(lote => lote.Producto.Id == idProducto))
        {
            throw new InvalidOperationException("No se puede deshabilitar el control de lotes de un producto con lotes registrados.");
        }

        if (requiereControlLote && requiereControlCaducidad &&
            lotes.Any(lote => lote.Producto.Id == idProducto &&
                lote.Estado != EstadoLote.Retirado && lote.FechaCaducidad is null))
        {
            throw new InvalidOperationException("Los lotes disponibles y bloqueados deben tener fecha de caducidad para habilitar este control.");
        }

        producto.ConfigurarControlInventario(requiereControlLote, requiereControlCaducidad);
        return true;
    }

    public bool AgregarStock(Guid idProducto, int cantidad)
    {
        var producto = BuscarProducto(idProducto);
        if (producto is null || !producto.Activo || cantidad <= 0)
        {
            return false;
        }

        producto.AgregarStock(cantidad);
        return true;
    }

    public bool DesactivarProducto(Guid idProducto)
    {
        var producto = BuscarProducto(idProducto);
        if (producto is null || !producto.Activo)
        {
            return false;
        }

        producto.Desactivar();
        return true;
    }

    public bool ActivarProducto(Guid idProducto)
    {
        var producto = BuscarProducto(idProducto);
        if (producto is null || producto.Activo)
        {
            return false;
        }

        producto.Activar();
        return true;
    }

    public void MostrarInventario()
    {
        MostrarInventario(incluirInactivos: false);
    }

    public void MostrarInventario(bool incluirInactivos)
    {
        foreach (var producto in ObtenerProductos(incluirInactivos))
        {
            Console.WriteLine($"ID: {producto.Id}");
            Console.WriteLine($"SKU: {producto.SKU}");
            Console.WriteLine($"Nombre: {producto.Nombre}");
            Console.WriteLine($"Nombre genérico: {producto.NombreGenerico ?? "N/D"}");
            Console.WriteLine($"Código de barras: {producto.CodigoBarras ?? "N/D"}");
            Console.WriteLine($"Categoría: {producto.Categoria.Nombre}");
            if (producto.Laboratorio is { } laboratorio)
            {
                Console.WriteLine($"Laboratorio: {laboratorio.Nombre}");
            }

            Console.WriteLine($"Concentración: {producto.Concentracion ?? "N/D"}");
            Console.WriteLine($"Forma farmacéutica: {producto.FormaFarmaceutica ?? "N/D"}");
            Console.WriteLine($"Presentación: {producto.Presentacion ?? "N/D"}");
            Console.WriteLine($"Precio de venta: {producto.PrecioVenta:F2}");
            Console.WriteLine($"Costo de referencia: {producto.CostoReferencia:F2}");
            Console.WriteLine($"Utilidad unitaria: {producto.UtilidadUnitaria:F2}");
            var margen = producto.MargenBruto is decimal porcentaje ? $"{porcentaje:F2}%" : "N/D";
            Console.WriteLine($"Margen bruto: {margen}");
            Console.WriteLine($"Cantidad temporal: {producto.Cantidad}");
            Console.WriteLine($"Estado: {(producto.Activo ? "Activo" : "Inactivo")}");
            Console.WriteLine("-----------------------------");
        }
    }

    public bool AgregarAlmacen(Almacen almacen)
    {
        ArgumentNullException.ThrowIfNull(almacen);

        if (almacenes.Any(registrado => registrado.Id == almacen.Id || registrado.CodigoAlmacen == almacen.CodigoAlmacen))
        {
            return false;
        }

        almacenes.Add(almacen);
        return true;
    }

    public Almacen? BuscarAlmacen(Guid idAlmacen)
    {
        return almacenes.FirstOrDefault(almacen => almacen.Id == idAlmacen);
    }

    public Almacen? BuscarAlmacenPorCodigo(string codigoAlmacen)
    {
        var codigoNormalizado = NormalizarCodigoAlmacen(codigoAlmacen);
        return almacenes.FirstOrDefault(almacen => almacen.CodigoAlmacen == codigoNormalizado);
    }

    public IReadOnlyList<Almacen> ObtenerAlmacenes(bool incluirInactivos = false)
    {
        return almacenes.Where(almacen => incluirInactivos || almacen.Activo).ToArray();
    }

    public bool EditarAlmacen(Guid idAlmacen, string codigoAlmacen, string nombre, string? ubicacion)
    {
        var almacen = BuscarAlmacen(idAlmacen);
        if (almacen is null)
        {
            return false;
        }

        var codigoNormalizado = NormalizarCodigoAlmacen(codigoAlmacen);
        if (almacenes.Any(registrado => registrado.Id != idAlmacen && registrado.CodigoAlmacen == codigoNormalizado))
        {
            return false;
        }

        almacen.EditarInformacion(codigoNormalizado, nombre, ubicacion);
        return true;
    }

    public bool ActivarAlmacen(Guid idAlmacen)
    {
        var almacen = BuscarAlmacen(idAlmacen);
        if (almacen is null || almacen.Activo)
        {
            return false;
        }

        almacen.Activar();
        return true;
    }

    public bool DesactivarAlmacen(Guid idAlmacen)
    {
        var almacen = BuscarAlmacen(idAlmacen);
        if (almacen is null || !almacen.Activo)
        {
            return false;
        }

        almacen.Desactivar();
        return true;
    }

    public bool AgregarLote(Lote lote)
    {
        ArgumentNullException.ThrowIfNull(lote);

        var producto = BuscarProducto(lote.Producto.Id);
        if (producto is null || !ReferenceEquals(producto, lote.Producto) ||
            !producto.Activo || !producto.RequiereControlLote ||
            (producto.RequiereControlCaducidad && lote.FechaCaducidad is null))
        {
            return false;
        }

        if (lotes.Any(registrado => registrado.Id == lote.Id) ||
            BuscarLotePorNumero(producto.Id, lote.NumeroLote) is not null)
        {
            return false;
        }

        lotes.Add(lote);
        return true;
    }

    public Lote? BuscarLote(Guid idLote)
    {
        return lotes.FirstOrDefault(lote => lote.Id == idLote);
    }

    public Lote? BuscarLotePorNumero(Guid idProducto, string numeroLote)
    {
        if (string.IsNullOrWhiteSpace(numeroLote))
        {
            throw new ArgumentException("El número de lote es obligatorio.", nameof(numeroLote));
        }

        var numeroNormalizado = numeroLote.Trim();
        return lotes.FirstOrDefault(lote => lote.Producto.Id == idProducto &&
            string.Equals(lote.NumeroLote, numeroNormalizado, StringComparison.OrdinalIgnoreCase));
    }

    public IReadOnlyList<Lote> ObtenerLotesPorProducto(Guid idProducto)
    {
        return lotes.Where(lote => lote.Producto.Id == idProducto).ToArray();
    }

    public bool ActualizarFechaCaducidadLote(Guid idLote, DateOnly? fechaCaducidad)
    {
        var lote = BuscarLote(idLote);
        if (lote is null)
        {
            return false;
        }

        lote.ActualizarFechaCaducidad(fechaCaducidad);
        return true;
    }

    public bool BloquearLote(Guid idLote)
    {
        var lote = BuscarLote(idLote);
        if (lote is null)
        {
            return false;
        }

        lote.Bloquear();
        return true;
    }

    public bool DesbloquearLote(Guid idLote)
    {
        var lote = BuscarLote(idLote);
        if (lote is null)
        {
            return false;
        }

        lote.Desbloquear();
        return true;
    }

    public bool RetirarLote(Guid idLote)
    {
        var lote = BuscarLote(idLote);
        if (lote is null)
        {
            return false;
        }

        lote.Retirar();
        return true;
    }

    private static string NormalizarCodigoAlmacen(string codigoAlmacen)
    {
        if (string.IsNullOrWhiteSpace(codigoAlmacen))
        {
            throw new ArgumentException("El código del almacén es obligatorio.", nameof(codigoAlmacen));
        }

        return codigoAlmacen.Trim().ToUpperInvariant();
    }

    private static string NormalizarSKU(string sku)
    {
        if (string.IsNullOrWhiteSpace(sku))
        {
            throw new ArgumentException(
                "El SKU no puede ser nulo, vacío ni contener solo espacios en blanco.",
                nameof(sku));
        }

        return sku.Trim().ToUpperInvariant();
    }
}
