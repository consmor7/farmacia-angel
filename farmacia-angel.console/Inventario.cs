public class Inventario
{
    private readonly List<Producto> productos = new();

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
