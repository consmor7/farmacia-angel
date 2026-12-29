using System.Globalization;

var pruebas = new EjecutorPruebas();
pruebas.Modulo("EntidadBase", ProbarEntidadBase);
pruebas.Modulo("Laboratorio", ProbarLaboratorio);
pruebas.Modulo("Categoria", ProbarCategoria);
pruebas.Modulo("Producto", ProbarProducto);
pruebas.Modulo("Relaciones entre entidades", ProbarRelaciones);
pruebas.Modulo("Información financiera", ProbarFinanzas);
pruebas.Modulo("Inventario", ProbarInventario);
pruebas.Modulo("Stock y control de inventario", ProbarStockYControl);
pruebas.Modulo("Integridad y trazabilidad", ProbarIntegridad);
pruebas.Modulo("Integración funcional", ProbarIntegracion);
pruebas.Modulo("Almacenes", ProbarAlmacenes);
pruebas.Modulo("Lotes", ProbarLotes);
pruebas.Modulo("Inventario de almacenes y lotes", ProbarInventarioAlmacenesYLotes);
pruebas.Modulo("Integración del bloque 2.2", ProbarIntegracionAlmacenesYLotes);
return pruebas.Resumir();

static void ProbarEntidadBase(EjecutorPruebas pruebas)
{
    pruebas.Probar("Identificadores automáticos", "Cada instancia tiene un Guid propio y no vacío.", v =>
    {
        EntidadBase[] entidades = [new Laboratorio("Bayer"), new Laboratorio("Pfizer"), new Categoria("Analgésicos"), NuevoProducto()];
        v.Igual(false, entidades.Any(entidad => entidad.Id == Guid.Empty), "Hay identificadores vacíos");
        v.Igual(entidades.Length, entidades.Select(entidad => entidad.Id).Distinct().Count(), "Identificadores distintos");
    });
    pruebas.Probar("Fechas iniciales en entidades derivadas", "FechaCreacion está en UTC y FechaModificacion empieza en null.", v =>
    {
        var inicio = DateTimeOffset.UtcNow;
        EntidadBase[] entidades = [new Laboratorio("Bayer"), new Categoria("Analgésicos"), NuevoProducto()];
        foreach (var entidad in entidades)
        {
            v.Registro(entidad.FechaCreacion, inicio, $"{entidad.GetType().Name}.FechaCreacion");
            v.Igual<DateTimeOffset?>(null, entidad.FechaModificacion, $"{entidad.GetType().Name}.FechaModificacion");
        }
    });
    pruebas.Probar("Identidad después de una edición", "Editar registra la modificación y conserva Id y FechaCreacion.", v =>
    {
        var laboratorio = new Laboratorio("Bayer");
        var antes = DatosLaboratorio.De(laboratorio);
        var inicio = DateTimeOffset.UtcNow;
        laboratorio.EditarNombre("Nuevo nombre");
        v.Registro(laboratorio.FechaModificacion, inicio);
        v.Estado(antes with { Nombre = "Nuevo nombre", FechaModificacion = laboratorio.FechaModificacion },
            DatosLaboratorio.De(laboratorio), "Laboratorio");
    });
}

static void ProbarLaboratorio(EjecutorPruebas pruebas)
{
    pruebas.Probar("Creación y nombre normalizado", "Recorta el nombre y empieza activo, sin fecha de modificación.", v =>
    {
        var laboratorio = new Laboratorio("  Bayer  ");
        v.Igual("Bayer", laboratorio.Nombre, "Nombre");
        v.Igual(true, laboratorio.Activo, "Activo");
        v.Igual<DateTimeOffset?>(null, laboratorio.FechaModificacion, "FechaModificacion");
    });
    foreach (var (caso, nombre) in TextosInvalidos())
    {
        pruebas.Probar($"Constructor con nombre {caso}", "ArgumentException para nombre.", v =>
            v.Lanza<ArgumentException>(() => new Laboratorio(nombre!), "nombre"));
    }
    pruebas.Probar("Ediciones de nombre válidas y equivalentes", "Guarda el nombre normalizado y registra cada edición.", v =>
    {
        var laboratorio = new Laboratorio("Bayer");
        var antes = DatosLaboratorio.De(laboratorio);
        var inicio = DateTimeOffset.UtcNow;
        laboratorio.EditarNombre(" Bayer ");
        v.Registro(laboratorio.FechaModificacion, inicio);
        v.Estado(antes with { FechaModificacion = laboratorio.FechaModificacion },
            DatosLaboratorio.De(laboratorio), "Edición equivalente del laboratorio");

        inicio = DateTimeOffset.UtcNow;
        laboratorio.EditarNombre("  Laboratorio nuevo  ");
        v.Registro(laboratorio.FechaModificacion, inicio);
        v.Estado(antes with { Nombre = "Laboratorio nuevo", FechaModificacion = laboratorio.FechaModificacion },
            DatosLaboratorio.De(laboratorio), "Laboratorio");
    });
    pruebas.Probar("Ediciones inválidas", "Rechaza nombres nulos, vacíos y en blanco sin alterar el estado.", v =>
    {
        var laboratorio = new Laboratorio("Bayer");
        laboratorio.EditarNombre("Nombre vigente");
        var antes = DatosLaboratorio.De(laboratorio);
        foreach (var (caso, nombre) in TextosInvalidos())
        {
            v.Lanza<ArgumentException>(() => laboratorio.EditarNombre(nombre!), "nombre", caso);
            v.Estado(antes, DatosLaboratorio.De(laboratorio), $"Laboratorio con nombre {caso}");
        }
    });
    pruebas.Probar("Desactivación y reactivación repetidas", "Conserva identidad y nombre y registra cada llamada.", v =>
    {
        var laboratorio = new Laboratorio("Bayer");
        var antes = DatosLaboratorio.De(laboratorio);
        foreach (bool activo in new[] { true, false, false, true, true })
        {
            var inicio = DateTimeOffset.UtcNow;
            if (activo)
            {
                laboratorio.Activar();
            }
            else
            {
                laboratorio.Desactivar();
            }

            v.Registro(laboratorio.FechaModificacion, inicio);
            v.Estado(antes with { Activo = activo, FechaModificacion = laboratorio.FechaModificacion },
                DatosLaboratorio.De(laboratorio), $"Laboratorio con Activo={activo}");
        }
    });
}

static void ProbarCategoria(EjecutorPruebas pruebas)
{
    pruebas.Probar("Creación con y sin descripción", "Recorta el nombre, conserva la descripción literal y empieza activa.", v =>
    {
        var categoria = new Categoria(" Analgésicos ", "  Texto literal  ");
        v.Igual("Analgésicos", categoria.Nombre, "Nombre");
        v.Igual("  Texto literal  ", categoria.Descripcion, "Descripción literal");
        v.Igual<string?>(null, new Categoria("Otros").Descripcion, "Descripción omitida");
        v.Igual(true, categoria.Activo, "Activo");
        v.Igual<DateTimeOffset?>(null, categoria.FechaModificacion, "FechaModificacion");
    });
    foreach (var (caso, nombre) in TextosInvalidos())
    {
        pruebas.Probar($"Constructor con nombre {caso}", "ArgumentException para nombre.", v =>
            v.Lanza<ArgumentException>(() => new Categoria(nombre!), "nombre"));
    }
    pruebas.Probar("Cambiar y quitar la descripción", "Normaliza el nombre, admite null y registra incluso la edición equivalente.", v =>
    {
        var categoria = new Categoria("Original", "Descripción inicial");
        var antes = DatosCategoria.De(categoria);
        var inicio = DateTimeOffset.UtcNow;
        categoria.Editar(" Original ", "Descripción inicial");
        v.Registro(categoria.FechaModificacion, inicio);
        v.Estado(antes with { FechaModificacion = categoria.FechaModificacion },
            DatosCategoria.De(categoria), "Edición equivalente de la categoría");

        inicio = DateTimeOffset.UtcNow;
        categoria.Editar("  Analgésicos  ", "  Descripción editada  ");
        v.Registro(categoria.FechaModificacion, inicio);
        v.Estado(antes with { Nombre = "Analgésicos", Descripcion = "  Descripción editada  ", FechaModificacion = categoria.FechaModificacion },
            DatosCategoria.De(categoria), "Categoría editada");

        inicio = DateTimeOffset.UtcNow;
        categoria.Editar("Analgésicos", null);
        v.Registro(categoria.FechaModificacion, inicio);
        v.Estado(antes with { Nombre = "Analgésicos", Descripcion = null, FechaModificacion = categoria.FechaModificacion },
            DatosCategoria.De(categoria), "Categoría sin descripción");
    });
    pruebas.Probar("Ediciones inválidas", "Rechaza nombres inválidos antes de tocar la descripción o las fechas.", v =>
    {
        var categoria = new Categoria("Analgésicos");
        categoria.Editar("Analgésicos", "Vigente");
        var antes = DatosCategoria.De(categoria);
        foreach (var (caso, nombre) in TextosInvalidos())
        {
            v.Lanza<ArgumentException>(() => categoria.Editar(nombre!, "Otro texto"), "nombre", caso);
            v.Estado(antes, DatosCategoria.De(categoria), $"Categoría con nombre {caso}");
        }
    });
    pruebas.Probar("Desactivación y reactivación repetidas", "Conserva identidad y descripción y registra cada llamada.", v =>
    {
        var categoria = new Categoria("Analgésicos", "Descripción");
        var antes = DatosCategoria.De(categoria);
        foreach (bool activo in new[] { true, false, false, true, true })
        {
            var inicio = DateTimeOffset.UtcNow;
            if (activo)
            {
                categoria.Activar();
            }
            else
            {
                categoria.Desactivar();
            }

            v.Registro(categoria.FechaModificacion, inicio);
            v.Estado(antes with { Activo = activo, FechaModificacion = categoria.FechaModificacion },
                DatosCategoria.De(categoria), $"Categoría con Activo={activo}");
        }
    });
}

static void ProbarProducto(EjecutorPruebas pruebas)
{
    pruebas.Probar("Constructor con parámetros obligatorios", "Activo, sin laboratorio, stock cero y sin controles ni fecha de modificación.", v =>
    {
        var categoria = new Categoria("Analgésicos");
        var producto = new Producto("Paracetamol", "PAR-001", 35m, 20m, categoria);
        v.Igual(("Paracetamol", "PAR-001", 35m, 20m), (producto.Nombre, producto.SKU, producto.PrecioVenta, producto.CostoReferencia), "Datos iniciales");
        v.MismaReferencia(categoria, producto.Categoria, "Categoría");
        v.Igual<Laboratorio?>(null, producto.Laboratorio, "Laboratorio");
        v.Igual((0, true, false, false), (producto.Cantidad, producto.Activo, producto.RequiereControlLote, producto.RequiereControlCaducidad), "Stock, activo y controles");
        v.Igual<DateTimeOffset?>(null, producto.FechaModificacion, "FechaModificacion");
    });
    pruebas.Probar("Constructor con stock y laboratorio", "Normaliza el SKU de forma invariable, recorta el nombre y guarda el stock.", v =>
    {
        var culturaAnterior = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("tr-TR");
            var categoria = new Categoria("Analgésicos");
            var laboratorio = new Laboratorio("Bayer");
            var producto = new Producto("  Paracetamol  ", "  sku-i  ", 35m, 20m, categoria, laboratorio, 10);
            v.Igual(("Paracetamol", "SKU-I", 10), (producto.Nombre, producto.SKU, producto.Cantidad), "Nombre, SKU y stock");
            v.MismaReferencia(laboratorio, producto.Laboratorio, "Laboratorio");
        }
        finally
        {
            CultureInfo.CurrentCulture = culturaAnterior;
        }
    });
    pruebas.Probar("Constructor con valores numéricos en cero", "Acepta precio, costo y cantidad cero y laboratorio nulo explícito.", v =>
    {
        var producto = new Producto("Paracetamol", "PAR-001", 0m, 0m, new Categoria("Analgésicos"), laboratorio: null, cantidad: 0);
        v.Igual((0m, 0m, 0), (producto.PrecioVenta, producto.CostoReferencia, producto.Cantidad), "Precio, costo y stock");
        v.Igual<Laboratorio?>(null, producto.Laboratorio, "Laboratorio");
    });
    foreach (var (caso, texto) in TextosInvalidos())
    {
        pruebas.Probar($"Constructor con nombre {caso}", "ArgumentException para nombre.", v =>
            v.Lanza<ArgumentException>(() => new Producto(texto!, "PAR-001", 35m, 20m, new Categoria("Analgésicos")), "nombre"));
        pruebas.Probar($"Constructor con SKU {caso}", "ArgumentException para sku.", v =>
            v.Lanza<ArgumentException>(() => NuevoProducto(sku: texto!), "sku"));
    }
    pruebas.Probar("Constructor con montos o stock negativos y categoría nula", "Rechaza cada argumento con el tipo y parámetro correctos.", v =>
    {
        v.Lanza<ArgumentOutOfRangeException>(() => NuevoProducto(precio: -0.01m), "precioVenta");
        v.Lanza<ArgumentOutOfRangeException>(() => NuevoProducto(costo: -0.01m), "costoReferencia");
        v.Lanza<ArgumentOutOfRangeException>(() => NuevoProducto(cantidad: -1), "cantidad");
        v.Lanza<ArgumentNullException>(() => new Producto("Paracetamol", "PAR-001", 35m, 20m, null!), "categoria");
    });
    pruebas.Probar("Edición comercial normalizada", "Actualiza los cinco campos, conserva ceros iniciales y registra el cambio.", v =>
    {
        var producto = NuevoProducto(cantidad: 10);
        var antes = DatosProducto.De(producto);
        var inicio = DateTimeOffset.UtcNow;
        producto.EditarInformacion("  Paracetamol 500 mg ", " par-500 ", " paracetamol ", " Caja ", " 000123 ");
        v.Cambio(producto, antes with
        {
            Nombre = "Paracetamol 500 mg", SKU = "PAR-500", NombreGenerico = "paracetamol", Descripcion = "Caja", CodigoBarras = "000123"
        }, inicio);
    });
    pruebas.Probar("Opcionales comerciales vacíos", "Convierte cadena vacía, espacios y null en valores nulos.", v =>
    {
        var producto = NuevoProducto();
        producto.EditarInformacion(producto.Nombre, producto.SKU, "Genérico", "Descripción", "000123");
        var antes = DatosProducto.De(producto);
        var inicio = DateTimeOffset.UtcNow;
        producto.EditarInformacion(producto.Nombre, producto.SKU, "", " \t ", null);
        v.Cambio(producto, antes with { NombreGenerico = null, Descripcion = null, CodigoBarras = null }, inicio);
    });
    pruebas.Probar("Ediciones comerciales inválidas", "Rechaza el nombre o SKU inválido y conserva el estado completo.", v =>
    {
        var producto = NuevoProducto();
        producto.EditarInformacion(producto.Nombre, producto.SKU, "Genérico", "Descripción", "000123");
        var antes = DatosProducto.De(producto);
        foreach (var (caso, texto) in TextosInvalidos())
        {
            v.Lanza<ArgumentException>(() => producto.EditarInformacion(texto!, "NUEVO", null, null, null), "nombre", caso);
            v.Estado(antes, DatosProducto.De(producto), "Después de rechazar el nombre");
            v.Lanza<ArgumentException>(() => producto.EditarInformacion("Nuevo", texto!, null, null, null), "sku", caso);
            v.Estado(antes, DatosProducto.De(producto), "Después de rechazar el SKU");
        }
    });
    pruebas.Probar("Edición comercial equivalente", "La normalización deja los mismos valores y conserva FechaModificacion.", v =>
    {
        var producto = NuevoProducto();
        producto.EditarInformacion(producto.Nombre, producto.SKU, "Genérico", null, "00123");
        var antes = DatosProducto.De(producto);
        producto.EditarInformacion(" Paracetamol ", " par-001 ", " Genérico ", "  ", " 00123 ");
        v.Estado(antes, DatosProducto.De(producto), "Producto");
    });
    pruebas.Probar("Información farmacéutica y opcionales", "Normaliza los tres campos, admite nulos y conserva el resto del producto.", v =>
    {
        var producto = NuevoProducto(cantidad: 10);
        var inicial = DatosProducto.De(producto);
        var inicio = DateTimeOffset.UtcNow;
        producto.EditarInformacionFarmaceutica(" 500 mg ", " Tableta ", " Caja de 20 ");
        v.Cambio(producto, inicial with { Concentracion = "500 mg", FormaFarmaceutica = "Tableta", Presentacion = "Caja de 20" }, inicio);

        var antes = DatosProducto.De(producto);
        producto.EditarInformacionFarmaceutica("500 mg", " Tableta", "Caja de 20 ");
        v.Estado(antes, DatosProducto.De(producto), "Edición equivalente");

        inicio = DateTimeOffset.UtcNow;
        producto.EditarInformacionFarmaceutica(null, "", " \t ");
        v.Cambio(producto, inicial, inicio);
    });
    pruebas.Probar("Activación y desactivación directas", "Conserva identidad y stock y registra solo los cambios efectivos.", v =>
    {
        var producto = NuevoProducto(cantidad: 10);
        var inicial = DatosProducto.De(producto);
        producto.Activar();
        v.Estado(inicial, DatosProducto.De(producto), "Activación de un producto activo");

        var inicio = DateTimeOffset.UtcNow;
        producto.Desactivar();
        v.Cambio(producto, inicial with { Activo = false }, inicio);
        var inactivo = DatosProducto.De(producto);
        producto.Desactivar();
        v.Estado(inactivo, DatosProducto.De(producto), "Desactivación repetida");

        inicio = DateTimeOffset.UtcNow;
        producto.Activar();
        v.Cambio(producto, inicial, inicio);
        var activo = DatosProducto.De(producto);
        producto.Activar();
        v.Estado(activo, DatosProducto.De(producto), "Activación repetida");
    });
}

static void ProbarRelaciones(EjecutorPruebas pruebas)
{
    pruebas.Probar("Relaciones compartidas", "Dos productos conservan las referencias y ven las ediciones de las entidades relacionadas.", v =>
    {
        var categoria = new Categoria("Analgésicos");
        var laboratorio = new Laboratorio("Bayer");
        var primero = new Producto("Paracetamol", "PAR-001", 35m, 20m, categoria, laboratorio);
        var segundo = new Producto("Ibuprofeno", "IBU-001", 50m, 30m, categoria, laboratorio);
        var antesPrimero = DatosProducto.De(primero);
        var antesSegundo = DatosProducto.De(segundo);
        categoria.Editar("Medicamentos", "Descripción compartida");
        laboratorio.EditarNombre("Laboratorio compartido");

        foreach (var producto in new[] { primero, segundo })
        {
            v.MismaReferencia(categoria, producto.Categoria, $"{producto.SKU}.Categoria");
            v.MismaReferencia(laboratorio, producto.Laboratorio, $"{producto.SKU}.Laboratorio");
            v.Igual(("Medicamentos", "Laboratorio compartido"), (producto.Categoria.Nombre, producto.Laboratorio?.Nombre), "Nombres visibles");
        }

        var categoriaEditada = DatosCategoria.De(categoria);
        var laboratorioEditado = DatosLaboratorio.De(laboratorio);
        v.Estado(antesPrimero with { Categoria = categoriaEditada, Laboratorio = laboratorioEditado }, DatosProducto.De(primero), "Primer producto");
        v.Estado(antesSegundo with { Categoria = categoriaEditada, Laboratorio = laboratorioEditado }, DatosProducto.De(segundo), "Segundo producto");
    });
    pruebas.Probar("Cambiar referencias en un solo producto", "Adopta la categoría y el laboratorio nuevos; el otro producto conserva los originales.", v =>
    {
        var producto = NuevoProducto();
        var categoriaOriginal = producto.Categoria;
        var laboratorioOriginal = producto.Laboratorio;
        var control = new Producto("Ibuprofeno", "IBU-001", 50m, 30m, categoriaOriginal, laboratorioOriginal);
        var estadoControl = DatosProducto.De(control);
        var antes = DatosProducto.De(producto);
        var categoriaNueva = new Categoria(categoriaOriginal.Nombre);
        var laboratorioNuevo = new Laboratorio("Bayer");

        var inicio = DateTimeOffset.UtcNow;
        producto.CambiarCategoria(categoriaNueva);
        v.MismaReferencia(categoriaNueva, producto.Categoria, "Categoría nueva");
        v.Cambio(producto, antes with { Categoria = DatosCategoria.De(categoriaNueva) }, inicio);

        antes = DatosProducto.De(producto);
        inicio = DateTimeOffset.UtcNow;
        producto.CambiarLaboratorio(laboratorioNuevo);
        v.MismaReferencia(laboratorioNuevo, producto.Laboratorio, "Laboratorio nuevo");
        v.Cambio(producto, antes with { Laboratorio = DatosLaboratorio.De(laboratorioNuevo) }, inicio);
        v.MismaReferencia(categoriaOriginal, control.Categoria, "Categoría del control");
        v.MismaReferencia(laboratorioOriginal, control.Laboratorio, "Laboratorio del control");
        v.Estado(estadoControl, DatosProducto.De(control), "Control");
    });
    pruebas.Probar("Categoría nula", "ArgumentNullException para categoria y estado intacto.", v =>
    {
        var producto = NuevoProducto();
        var antes = DatosProducto.De(producto);
        v.Lanza<ArgumentNullException>(() => producto.CambiarCategoria(null!), "categoria");
        v.Estado(antes, DatosProducto.De(producto), "Producto");
    });
    pruebas.Probar("Referencias equivalentes y retiro del laboratorio", "Conserva la fecha para la misma referencia y registra el retiro del laboratorio.", v =>
    {
        var producto = NuevoProducto();
        var inicial = DatosProducto.De(producto);
        producto.CambiarCategoria(producto.Categoria);
        producto.CambiarLaboratorio(producto.Laboratorio);
        v.Estado(inicial, DatosProducto.De(producto), "Mismas referencias");

        var inicio = DateTimeOffset.UtcNow;
        producto.CambiarLaboratorio(null);
        v.Cambio(producto, inicial with { Laboratorio = null }, inicio);
        var antes = DatosProducto.De(producto);
        producto.CambiarLaboratorio(null);
        v.Estado(antes, DatosProducto.De(producto), "Laboratorio ya ausente");
    });
}

static void ProbarFinanzas(EjecutorPruebas pruebas)
{
    (decimal Precio, decimal Costo, decimal Utilidad, decimal? Margen)[] escenarios =
    [
        (35m, 20m, 15m, 42.857142857142857m),
        (100m, 60m, 40m, 40m),
        (50m, 50m, 0m, 0m),
        (40m, 50m, -10m, -25m),
        (0m, 20m, -20m, null),
        (100m, 0m, 100m, 100m),
        (0m, 0m, 0m, null)
    ];
    foreach (var (precio, costo, utilidad, margen) in escenarios)
    {
        pruebas.Probar($"Precio {precio}, costo {costo}", $"Utilidad {utilidad} y margen {(margen is null ? "null" : $"{margen}%")}.", v =>
        {
            var producto = NuevoProducto(precio: precio, costo: costo);
            v.Igual(utilidad, producto.UtilidadUnitaria, "Utilidad");
            if (precio == 35m)
            {
                v.Cerca(margen!.Value, producto.MargenBruto, 0.000000000001m, "Margen porcentual");
            }
            else
            {
                v.Igual(margen, producto.MargenBruto, "Margen porcentual");
            }
        });
    }

    pruebas.Probar("Actualizar precio y costo", "Recalcula utilidad y margen en cada cambio y permite vender por debajo del costo.", v =>
    {
        var producto = NuevoProducto(precio: 100m, costo: 60m);
        var antes = DatosProducto.De(producto);
        var inicio = DateTimeOffset.UtcNow;
        producto.ActualizarPrecio(50m);
        v.Cambio(producto, antes with { PrecioVenta = 50m, UtilidadUnitaria = -10m, MargenBruto = -20m }, inicio);

        antes = DatosProducto.De(producto);
        inicio = DateTimeOffset.UtcNow;
        producto.ActualizarCosto(25m);
        v.Cambio(producto, antes with { CostoReferencia = 25m, UtilidadUnitaria = 25m, MargenBruto = 50m }, inicio);
    });
    pruebas.Probar("Actualizar montos a cero", "Acepta cero en precio y costo y calcula un margen nulo.", v =>
    {
        var producto = NuevoProducto();
        var inicial = DatosProducto.De(producto);
        var inicio = DateTimeOffset.UtcNow;
        producto.ActualizarPrecio(0m);
        v.Cambio(producto, inicial with { PrecioVenta = 0m, UtilidadUnitaria = -20m, MargenBruto = null }, inicio);

        inicio = DateTimeOffset.UtcNow;
        producto.ActualizarCosto(0m);
        v.Cambio(producto, inicial with { PrecioVenta = 0m, CostoReferencia = 0m, UtilidadUnitaria = 0m, MargenBruto = null }, inicio);
    });
    pruebas.Probar("Montos negativos y equivalentes", "Los rechazos y las actualizaciones equivalentes conservan el estado y la fecha.", v =>
    {
        var producto = NuevoProducto();
        producto.ActualizarPrecio(40m);
        producto.ActualizarCosto(30m);
        var antes = DatosProducto.De(producto);

        v.Lanza<ArgumentOutOfRangeException>(() => producto.ActualizarPrecio(-0.01m), "precioVenta");
        v.Estado(antes, DatosProducto.De(producto), "Después de rechazar el precio");
        v.Lanza<ArgumentOutOfRangeException>(() => producto.ActualizarCosto(-0.01m), "costoReferencia");
        v.Estado(antes, DatosProducto.De(producto), "Después de rechazar el costo");
        producto.ActualizarPrecio(40.00m);
        producto.ActualizarCosto(30.00m);
        v.Estado(antes, DatosProducto.De(producto), "Después de actualizaciones equivalentes");
    });
}

static void ProbarInventario(EjecutorPruebas pruebas)
{
    // Las altas y ediciones a través de Inventario protegen la unicidad del SKU.
    // Las consultas conservan las referencias mutables y Producto también permite operaciones directas.
    ProbarCatalogo(pruebas, "Registrar un producto", "Retorna true e incorpora el producto junto al control.",
        (v, inventario, producto, _) =>
        {
            var antes = DatosProducto.De(producto);
            v.Igual(true, inventario.AgregarProducto(producto), "Registro");
            v.Igual(2, inventario.ObtenerProductos().Count, "Productos");
            v.Estado(antes, DatosProducto.De(producto), "Producto registrado");
        }, registrarProducto: false);
    ProbarCatalogo(pruebas, "Registro de null", "ArgumentNullException para producto y catálogo intacto.",
        (v, inventario, producto, _) =>
        {
            var antes = DatosProducto.De(producto);
            v.Lanza<ArgumentNullException>(() => inventario.AgregarProducto(null!), "producto");
            v.Igual(2, inventario.ObtenerProductos().Count, "Productos");
            v.Estado(antes, DatosProducto.De(producto), "Producto registrado");
        });
    ProbarCatalogo(pruebas, "Registrar de nuevo la misma instancia", "Retorna false y conserva catálogo y productos.",
        (v, inventario, producto, _) =>
        {
            var antes = DatosProducto.De(producto);
            v.Igual(false, inventario.AgregarProducto(producto), "Registro repetido");
            v.Igual(2, inventario.ObtenerProductos().Count, "Productos");
            v.Estado(antes, DatosProducto.De(producto), "Producto");
        });
    foreach (bool activo in new[] { true, false })
    {
        ProbarCatalogo(pruebas, $"Registro duplicado con producto {(activo ? "activo" : "inactivo")}",
            "Rechaza el SKU duplicado aunque varíen sus espacios y mayúsculas.",
            (v, inventario, producto, _) =>
            {
                if (!activo)
                {
                    v.Igual(true, inventario.DesactivarProducto(producto.Id), "Desactivación");
                }

                var antes = DatosProducto.De(producto);
                var duplicado = NuevoProducto(sku: " par-001 ");
                v.Igual(false, inventario.AgregarProducto(duplicado), "Registro duplicado");
                v.Igual<Producto?>(null, inventario.BuscarProducto(duplicado.Id), "ID del duplicado");
                v.MismaReferencia(producto, inventario.BuscarProductoPorSKU("PAR-001"), "Referencia por SKU");
                v.Igual(2, inventario.ObtenerProductos(incluirInactivos: true).Count, "Productos");
                v.Estado(antes, DatosProducto.De(producto), "Producto original");
            });
    }
    ProbarCatalogo(pruebas, "Búsqueda por ID existente e inexistente", "Retorna la instancia registrada o null.",
        (v, inventario, producto, _) =>
        {
            v.MismaReferencia(producto, inventario.BuscarProducto(producto.Id), "ID existente");
            v.Igual<Producto?>(null, inventario.BuscarProducto(Guid.Empty), "ID inexistente");
        });
    ProbarCatalogo(pruebas, "Búsquedas por SKU", "Localiza la referencia con SKU exacto o normalizado y retorna null si no existe.",
        (v, inventario, producto, _) =>
        {
            v.MismaReferencia(producto, inventario.BuscarProductoPorSKU("PAR-001"), "SKU exacto");
            v.MismaReferencia(producto, inventario.BuscarProductoPorSKU(" par-001 "), "SKU normalizado");
            v.Igual<Producto?>(null, inventario.BuscarProductoPorSKU("AUSENTE"), "SKU inexistente");
        });
    pruebas.Probar("Búsqueda de SKU inválido", "ArgumentException para sku en búsquedas nulas, vacías o en blanco.", v =>
    {
        var inventario = new Inventario();
        foreach (var (caso, sku) in TextosInvalidos())
        {
            v.Lanza<ArgumentException>(() => inventario.BuscarProductoPorSKU(sku!), "sku", caso);
        }
    });
    ProbarCatalogo(pruebas, "Desactivar y consultar por ID y SKU", "La baja lógica conserva estado, identidad y búsquedas e influye en el listado.",
        (v, inventario, producto, control) =>
        {
            var antes = DatosProducto.De(producto);
            var inicio = DateTimeOffset.UtcNow;
            v.Igual(true, inventario.DesactivarProducto(producto.Id), "Desactivación");
            v.Cambio(producto, antes with { Activo = false }, inicio);
            v.MismaReferencia(producto, inventario.BuscarProductoPorSKU(" par-001 "), "SKU inactivo");
            v.MismaReferencia(control, inventario.ObtenerProductos().Single(), "Único producto activo");
            var todos = inventario.ObtenerProductos(incluirInactivos: true);
            v.Igual(2, todos.Count, "Incluyendo inactivos");
            v.Igual(true, todos.Any(candidato => ReferenceEquals(candidato, producto)), "Incluye la referencia inactiva");
        });
    ProbarCatalogo(pruebas, "Independencia estructural del listado", "Los cambios al catálogo no cambian la copia previa, que conserva las referencias.",
        (v, inventario, producto, control) =>
        {
            var copia = inventario.ObtenerProductos();
            var adicional = NuevoProducto(sku: "ADICIONAL");
            v.Igual(true, inventario.AgregarProducto(adicional), "Registro adicional");
            v.Igual(2, copia.Count, "Elementos en la consulta anterior");
            foreach (var anterior in new[] { producto, control })
            {
                v.Igual(true, copia.Any(candidato => ReferenceEquals(candidato, anterior)), $"Referencia de {anterior.SKU}");
            }

            var consultaActual = inventario.ObtenerProductos();
            v.Igual(3, consultaActual.Count, "Elementos del catálogo actual");
            if (consultaActual is IList<Producto> lista && !lista.IsReadOnly)
            {
                lista.Clear();
            }
            else if (consultaActual is Producto[] arreglo)
            {
                arreglo[0] = adicional;
            }

            var catalogo = inventario.ObtenerProductos();
            v.Igual(3, catalogo.Count, "Elementos tras intentar cambiar la copia");
            foreach (var registrado in new[] { producto, control, adicional })
            {
                v.Igual(true, catalogo.Any(candidato => ReferenceEquals(candidato, registrado)), $"Sigue registrado {registrado.SKU}");
            }
        });
    ProbarCatalogo(pruebas, "Editar un producto existente", "Retorna true, normaliza la edición y conserva precio, costo y stock.",
        (v, inventario, producto, _) =>
        {
            var antes = DatosProducto.De(producto);
            var inicio = DateTimeOffset.UtcNow;
            v.Igual(true, inventario.EditarProducto(producto.Id, " Paracetamol 500 mg ", " par-500 ", " Paracetamol ", " Caja ", " 00123 "), "Edición");
            v.Cambio(producto, antes with
            {
                Nombre = "Paracetamol 500 mg", SKU = "PAR-500", NombreGenerico = "Paracetamol", Descripcion = "Caja", CodigoBarras = "00123"
            }, inicio);
            v.Igual<Producto?>(null, inventario.BuscarProductoPorSKU("PAR-001"), "SKU anterior");
            v.MismaReferencia(producto, inventario.BuscarProductoPorSKU("PAR-500"), "SKU vigente");
        });
    ProbarCatalogo(pruebas, "Editar conservando el SKU propio", "Acepta una edición con el mismo SKU aunque el argumento llegue sin normalizar.",
        (v, inventario, producto, _) =>
        {
            var antes = DatosProducto.De(producto);
            var inicio = DateTimeOffset.UtcNow;
            v.Igual(true, inventario.EditarProducto(producto.Id, "Nuevo nombre", " par-001 ", null, null, null), "Edición");
            v.Cambio(producto, antes with { Nombre = "Nuevo nombre" }, inicio);
        });
    foreach (bool activo in new[] { true, false })
    {
        ProbarCatalogo(pruebas, $"Edición con SKU de otro producto {(activo ? "activo" : "inactivo")}",
            "Retorna false y conserva los productos y sus fechas.",
            (v, inventario, producto, _) =>
            {
                var titular = NuevoProducto(sku: "OCUPADO");
                v.Igual(true, inventario.AgregarProducto(titular), "Registro del titular");
                if (!activo)
                {
                    v.Igual(true, inventario.DesactivarProducto(titular.Id), "Desactivación del titular");
                }

                var antes = DatosProducto.De(producto);
                var antesTitular = DatosProducto.De(titular);
                v.Igual(false, inventario.EditarProducto(producto.Id, "Otro nombre", " ocupado ", "Genérico", "Otra descripción", "999"), "Edición duplicada");
                v.Estado(antes, DatosProducto.De(producto), "Producto que se quiso editar");
                v.Estado(antesTitular, DatosProducto.De(titular), "Titular del SKU");
            });
    }
    ProbarCatalogo(pruebas, "Operaciones para ID inexistente", "Todas retornan false sin modificar los productos registrados.",
        (v, inventario, producto, _) =>
        {
            var antes = DatosProducto.De(producto);
            var ausente = Guid.Empty;
            v.Igual(false, inventario.EditarProducto(ausente, "Otro", "OTRO", null, null, null), "Edición comercial");
            v.Igual(false, inventario.EditarInformacionFarmaceutica(ausente, "500 mg", null, null), "Edición farmacéutica");
            v.Igual(false, inventario.CambiarCategoria(ausente, new Categoria("Otra")), "Cambio de categoría");
            v.Igual(false, inventario.CambiarLaboratorio(ausente, new Laboratorio("Otro")), "Cambio de laboratorio");
            v.Igual(false, inventario.ActualizarPrecio(ausente, 42.50m), "Actualización de precio");
            v.Igual(false, inventario.ActualizarCosto(ausente, 25m), "Actualización de costo");
            v.Igual(false, inventario.ConfigurarControlInventario(ausente, true, true), "Configuración de controles");
            v.Igual(false, inventario.DesactivarProducto(ausente), "Desactivación");
            v.Igual(false, inventario.ActivarProducto(ausente), "Activación");
            v.Estado(antes, DatosProducto.De(producto), "Producto");
        });
    ProbarCatalogo(pruebas, "Delegar información farmacéutica y relaciones", "Las ediciones aceptadas actualizan el producto registrado.",
        (v, inventario, producto, _) =>
        {
            var categoria = new Categoria("Medicamentos");
            var laboratorio = new Laboratorio("Otro laboratorio");
            v.Igual(true, inventario.EditarInformacionFarmaceutica(producto.Id, " 500 mg ", " Tableta ", " Caja "), "Edición farmacéutica");
            v.Igual(("500 mg", "Tableta", "Caja"), (producto.Concentracion, producto.FormaFarmaceutica, producto.Presentacion), "Campos farmacéuticos");
            v.Igual(true, inventario.CambiarCategoria(producto.Id, categoria), "Cambio de categoría");
            v.MismaReferencia(categoria, producto.Categoria, "Categoría");
            v.Igual(true, inventario.CambiarLaboratorio(producto.Id, laboratorio), "Cambio de laboratorio");
            v.MismaReferencia(laboratorio, producto.Laboratorio, "Laboratorio");
            v.Igual(true, inventario.CambiarLaboratorio(producto.Id, null), "Retiro de laboratorio");
            v.Igual<Laboratorio?>(null, producto.Laboratorio, "Laboratorio retirado");
        });
    ProbarCatalogo(pruebas, "Actualizar precio y costo y configurar controles", "El inventario delega las operaciones aceptadas a la misma entidad.",
        (v, inventario, producto, _) =>
        {
            v.Igual(true, inventario.ActualizarPrecio(producto.Id, 42.50m), "Actualización de precio");
            v.Igual((42.50m, 20m, 10), (producto.PrecioVenta, producto.CostoReferencia, producto.Cantidad), "Precio, costo y stock tras actualizar precio");
            v.Igual(true, inventario.ActualizarCosto(producto.Id, 25m), "Actualización de costo");
            v.Igual((42.50m, 25m), (producto.PrecioVenta, producto.CostoReferencia), "Precio y costo");
            v.Igual(true, inventario.ConfigurarControlInventario(producto.Id, true, true), "Configuración");
            v.Igual((true, true), (producto.RequiereControlLote, producto.RequiereControlCaducidad), "Controles");
        });
    ProbarCatalogo(pruebas, "Propagación de argumentos inválidos", "Conserva el tipo y parámetro de cada excepción y mantiene el estado.",
        (v, inventario, producto, _) =>
        {
            var antes = DatosProducto.De(producto);
            v.Lanza<ArgumentException>(() => inventario.EditarProducto(producto.Id, " ", producto.SKU, null, null, null), "nombre");
            foreach (var (caso, sku) in TextosInvalidos())
            {
                v.Lanza<ArgumentException>(() => inventario.EditarProducto(producto.Id, "Nuevo", sku!, null, null, null), "sku", caso);
            }

            v.Lanza<ArgumentNullException>(() => inventario.CambiarCategoria(producto.Id, null!), "categoria");
            v.Lanza<ArgumentOutOfRangeException>(() => inventario.ActualizarPrecio(producto.Id, -1m), "precioVenta");
            v.Lanza<ArgumentOutOfRangeException>(() => inventario.ActualizarCosto(producto.Id, -1m), "costoReferencia");
            v.Lanza<ArgumentException>(() => inventario.ConfigurarControlInventario(producto.Id, false, true), "requiereControlLote");
            v.Estado(antes, DatosProducto.De(producto), "Producto");
        });
    ProbarCatalogo(pruebas, "Operaciones equivalentes", "Retornan true y conservan el estado; activar un activo devuelve false.",
        (v, inventario, producto, _) =>
        {
            var antes = DatosProducto.De(producto);
            v.Igual(true, inventario.EditarProducto(producto.Id, " Paracetamol ", " par-001 ", "", " ", null), "Edición comercial");
            v.Igual(true, inventario.EditarInformacionFarmaceutica(producto.Id, null, " ", ""), "Edición farmacéutica");
            v.Igual(true, inventario.CambiarCategoria(producto.Id, producto.Categoria), "Misma categoría");
            v.Igual(true, inventario.CambiarLaboratorio(producto.Id, producto.Laboratorio), "Mismo laboratorio");
            v.Igual(true, inventario.ActualizarPrecio(producto.Id, 35.00m), "Mismo precio");
            v.Igual(true, inventario.ActualizarCosto(producto.Id, 20.00m), "Mismo costo");
            v.Igual(true, inventario.ConfigurarControlInventario(producto.Id, false, false), "Mismos controles");
            v.Igual(false, inventario.ActivarProducto(producto.Id), "Activación repetida");
            v.Estado(antes, DatosProducto.De(producto), "Producto");
        });
    ProbarCatalogo(pruebas, "Desactivar nuevamente y reactivar", "Desactivar un inactivo devuelve false; reactivarlo lo devuelve al listado activo.",
        (v, inventario, producto, _) =>
        {
            var inicial = DatosProducto.De(producto);
            v.Igual(true, inventario.DesactivarProducto(producto.Id), "Primera desactivación");
            var inactivo = DatosProducto.De(producto);
            v.Igual(false, inventario.DesactivarProducto(producto.Id), "Desactivación repetida");
            v.Estado(inactivo, DatosProducto.De(producto), "Producto inactivo");
            var inicio = DateTimeOffset.UtcNow;
            v.Igual(true, inventario.ActivarProducto(producto.Id), "Reactivación");
            v.Cambio(producto, inicial, inicio);
            v.Igual(true, inventario.ObtenerProductos().Any(candidato => ReferenceEquals(candidato, producto)), "Presente en el listado activo");
        });
}

static void ProbarStockYControl(EjecutorPruebas pruebas)
{
    ProbarCatalogo(pruebas, "Incrementos consecutivos de stock", "Agregar 20 y luego 5 lleva el stock de 10 a 30 y 35.",
        (v, inventario, producto, _) =>
        {
            var antes = DatosProducto.De(producto);
            var inicio = DateTimeOffset.UtcNow;
            v.Igual(true, inventario.AgregarStock(producto.Id, 20), "Entrada de 20");
            v.Cambio(producto, antes with { Cantidad = 30 }, inicio);

            inicio = DateTimeOffset.UtcNow;
            v.Igual(true, inventario.AgregarStock(producto.Id, 5), "Entrada de 5");
            v.Cambio(producto, antes with { Cantidad = 35 }, inicio);
        });
    foreach (int cantidad in new[] { -10, 0 })
    {
        pruebas.Probar($"Producto.AgregarStock con {cantidad}", "ArgumentOutOfRangeException para cantidad y estado intacto.", v =>
        {
            var producto = NuevoProducto(cantidad: 10);
            var antes = DatosProducto.De(producto);
            v.Lanza<ArgumentOutOfRangeException>(() => producto.AgregarStock(cantidad), "cantidad");
            v.Estado(antes, DatosProducto.De(producto), "Producto");
        });
        ProbarCatalogo(pruebas, $"Inventario.AgregarStock con {cantidad}", "Retorna false sin modificar el producto.",
            (v, inventario, producto, _) =>
            {
                var antes = DatosProducto.De(producto);
                v.Igual(false, inventario.AgregarStock(producto.Id, cantidad), "Entrada rechazada");
                v.Estado(antes, DatosProducto.De(producto), "Producto");
            });
    }
    ProbarCatalogo(pruebas, "Entrada para ID inexistente", "Retorna false y conserva el catálogo.",
        (v, inventario, producto, _) =>
        {
            var antes = DatosProducto.De(producto);
            v.Igual(false, inventario.AgregarStock(Guid.Empty, 20), "Entrada rechazada");
            v.Estado(antes, DatosProducto.De(producto), "Producto");
        });
    ProbarCatalogo(pruebas, "Stock durante baja y después de reactivar", "Rechaza entradas en baja y las acepta al reactivar la misma instancia.",
        (v, inventario, producto, _) =>
        {
            v.Igual(true, inventario.DesactivarProducto(producto.Id), "Desactivación");
            var inactivo = DatosProducto.De(producto);
            v.Igual(false, inventario.AgregarStock(producto.Id, 20), "Entrada en baja");
            v.Estado(inactivo, DatosProducto.De(producto), "Producto inactivo");
            v.Igual(true, inventario.ActivarProducto(producto.Id), "Reactivación");
            var inicio = DateTimeOffset.UtcNow;
            v.Igual(true, inventario.AgregarStock(producto.Id, 20), "Entrada tras reactivar");
            v.Cambio(producto, inactivo with { Activo = true, Cantidad = 30 }, inicio);
        });
    pruebas.Probar("Límite de int y desbordamiento", "Permite llegar exactamente a int.MaxValue; ambas APIs propagan OverflowException sin cambiar el estado.", v =>
    {
        var producto = NuevoProducto(cantidad: int.MaxValue - 1);
        var inventario = new Inventario();
        v.Igual(true, inventario.AgregarProducto(producto), "Registro");
        var antes = DatosProducto.De(producto);
        var inicio = DateTimeOffset.UtcNow;
        producto.AgregarStock(1);
        v.Cambio(producto, antes with { Cantidad = int.MaxValue }, inicio);

        var limite = DatosProducto.De(producto);
        v.Lanza<OverflowException>(() => producto.AgregarStock(1), contexto: "Producto");
        v.Estado(limite, DatosProducto.De(producto), "Después del desbordamiento directo");
        v.Lanza<OverflowException>(() => inventario.AgregarStock(producto.Id, 1), contexto: "Inventario");
        v.Estado(limite, DatosProducto.De(producto), "Después del desbordamiento en inventario");
    });
    pruebas.Probar("Configuraciones válidas y equivalentes", "Admite false/false, true/false y true/true y conserva la fecha si se repiten.", v =>
    {
        var producto = NuevoProducto();
        var inicial = DatosProducto.De(producto);
        producto.ConfigurarControlInventario(false, false);
        v.Estado(inicial, DatosProducto.De(producto), "Configuración inicial equivalente");
        foreach (var (lote, caducidad) in new[] { (true, false), (true, true), (false, false) })
        {
            var inicio = DateTimeOffset.UtcNow;
            producto.ConfigurarControlInventario(lote, caducidad);
            v.Igual((lote, caducidad), (producto.RequiereControlLote, producto.RequiereControlCaducidad), "Controles");
            v.Cambio(producto, inicial with { RequiereControlLote = lote, RequiereControlCaducidad = caducidad }, inicio);

            var antes = DatosProducto.De(producto);
            producto.ConfigurarControlInventario(lote, caducidad);
            v.Estado(antes, DatosProducto.De(producto), "Configuración repetida");
        }
    });
    pruebas.Probar("Caducidad sin lote", "ArgumentException para requiereControlLote y preservación de ambos controles y la fecha.", v =>
    {
        var producto = NuevoProducto();
        producto.ConfigurarControlInventario(true, true);
        var antes = DatosProducto.De(producto);
        v.Lanza<ArgumentException>(() => producto.ConfigurarControlInventario(false, true), "requiereControlLote");
        v.Estado(antes, DatosProducto.De(producto), "Producto");
    });
}

static void ProbarIntegridad(EjecutorPruebas pruebas)
{
    ProbarCatalogo(pruebas, "Ediciones y rechazos en un catálogo compartido",
        "El cambio efectivo conserva identidad y creación; los rechazos y operaciones equivalentes conservan también la modificación.",
        (v, inventario, producto, control) =>
        {
            var inicial = DatosProducto.De(producto);
            var inicio = DateTimeOffset.UtcNow;
            v.Igual(true, inventario.EditarProducto(producto.Id, "Nombre vigente", "PAR-500", "Genérico", "Caja", "000123"), "Edición válida");
            v.Cambio(producto, inicial with
            {
                Nombre = "Nombre vigente", SKU = "PAR-500", NombreGenerico = "Genérico", Descripcion = "Caja", CodigoBarras = "000123"
            }, inicio);

            var vigente = DatosProducto.De(producto);
            v.Igual(false, inventario.EditarProducto(producto.Id, "Nombre rechazado", control.SKU, null, null, null), "SKU ocupado");
            v.Estado(vigente, DatosProducto.De(producto), "Después del rechazo por duplicidad");
            v.Lanza<ArgumentException>(() => inventario.EditarProducto(producto.Id, " ", "SKU-NUEVO", null, null, null), "nombre");
            v.Estado(vigente, DatosProducto.De(producto), "Después de la excepción de validación");
            v.Igual(true, inventario.EditarProducto(producto.Id, " Nombre vigente ", " par-500 ", "Genérico", " Caja ", "000123"), "Edición equivalente");
            v.Estado(vigente, DatosProducto.De(producto), "Después de la edición equivalente");
        });
    pruebas.Probar("Instantánea frente a referencias mutables", "Las instantáneas guardan valores; el catálogo comparte la misma entidad de categoría.", v =>
    {
        var categoria = new Categoria("Analgésicos");
        var primero = new Producto("Paracetamol", "PAR-001", 35m, 20m, categoria);
        var segundo = new Producto("Ibuprofeno", "IBU-001", 50m, 30m, categoria);
        var independiente = NuevoProducto(sku: "INDEPENDIENTE");
        var antesPrimero = DatosProducto.De(primero);
        var antesSegundo = DatosProducto.De(segundo);
        var antesIndependiente = DatosProducto.De(independiente);

        var inicio = DateTimeOffset.UtcNow;
        categoria.Editar("Medicamentos", "Descripción");
        v.Registro(categoria.FechaModificacion, inicio);
        v.Igual("Analgésicos", antesPrimero.Categoria.Nombre, "Nombre en la instantánea inicial");
        v.Igual("Medicamentos", primero.Categoria.Nombre, "Nombre en la referencia compartida");
        v.MismaReferencia(primero.Categoria, segundo.Categoria, "Categoría compartida");
        v.Estado(antesPrimero with { Categoria = DatosCategoria.De(categoria) }, DatosProducto.De(primero), "Primer producto");
        v.Estado(antesSegundo with { Categoria = DatosCategoria.De(categoria) }, DatosProducto.De(segundo), "Segundo producto");
        v.Estado(antesIndependiente, DatosProducto.De(independiente), "Producto independiente");
    });
}

static void ProbarIntegracion(EjecutorPruebas pruebas)
{
    pruebas.Probar("Ciclo de Paracetamol 500 mg", "Completa el alta, rechazo de duplicado, stock, cambio de precio, baja y reactivación.", v =>
    {
        var laboratorio = new Laboratorio("Bayer");
        v.Igual(("Bayer", true, (DateTimeOffset?)null), (laboratorio.Nombre, laboratorio.Activo, laboratorio.FechaModificacion), "Laboratorio inicial");
        var categoria = new Categoria("Analgésicos");
        v.Igual(("Analgésicos", true, (DateTimeOffset?)null), (categoria.Nombre, categoria.Activo, categoria.FechaModificacion), "Categoría inicial");

        var inventario = new Inventario();
        var producto = new Producto("Paracetamol 500 mg", "PAR-001", 35m, 20m, categoria, laboratorio, cantidad: 0);
        var inicial = DatosProducto.De(producto);
        v.Igual(0, producto.Cantidad, "Stock inicial");
        v.Igual(true, inventario.AgregarProducto(producto), "Registro");
        var duplicado = new Producto("Duplicado", " par-001 ", 40m, 20m, categoria);
        v.Igual(false, inventario.AgregarProducto(duplicado), "SKU duplicado");
        v.Igual(true, inventario.AgregarStock(producto.Id, 50), "Entrada de 50 unidades");
        v.Igual(true, inventario.ActualizarPrecio(producto.Id, 50m), "Precio a 50");
        v.Igual((30m, (decimal?)60m), (producto.UtilidadUnitaria, producto.MargenBruto), "Utilidad y margen");

        v.Igual(true, inventario.DesactivarProducto(producto.Id), "Baja lógica");
        v.Igual(false, producto.Activo, "Activo tras la baja");
        v.MismaReferencia(producto, inventario.BuscarProducto(producto.Id), "Identidad durante la baja");
        v.Igual(0, inventario.ObtenerProductos().Count, "Activos durante la baja");
        v.Igual(1, inventario.ObtenerProductos(incluirInactivos: true).Count, "Registrados durante la baja");
        var inactivo = DatosProducto.De(producto);
        v.Igual(false, inventario.AgregarStock(producto.Id, 5), "Entrada rechazada en baja");
        v.Estado(inactivo, DatosProducto.De(producto), "Producto tras el rechazo");

        var inicio = DateTimeOffset.UtcNow;
        v.Igual(true, inventario.ActivarProducto(producto.Id), "Reactivación");
        v.Cambio(producto, inicial with { PrecioVenta = 50m, UtilidadUnitaria = 30m, MargenBruto = 60m, Cantidad = 50 }, inicio);
        v.MismaReferencia(categoria, producto.Categoria, "Categoría original");
        v.MismaReferencia(laboratorio, producto.Laboratorio, "Laboratorio original");
        v.MismaReferencia(producto, inventario.BuscarProducto(inicial.Id), "ID original");
        v.MismaReferencia(producto, inventario.BuscarProductoPorSKU("PAR-001"), "SKU original");
        v.Igual<Producto?>(null, inventario.BuscarProducto(duplicado.Id), "Registro duplicado");
        v.MismaReferencia(producto, inventario.ObtenerProductos().Single(), "Único activo");
        v.MismaReferencia(producto, inventario.ObtenerProductos(incluirInactivos: true).Single(), "Único registrado");
    });
    pruebas.Probar("Presentación del inventario", "Imprime los campos del catálogo, formatea importes y filtra inactivos según la consulta.", v =>
    {
        var inventario = new Inventario();
        var categoria = new Categoria("Analgésicos");
        var producto = new Producto("Paracetamol", "PAR-001", 50m, 20.004m, categoria, new Laboratorio("Bayer"), cantidad: 8);
        producto.EditarInformacion("Paracetamol 500 mg", producto.SKU, "Paracetamol", null, "000123");
        producto.EditarInformacionFarmaceutica("500 mg", "Tableta", "Caja de 20");
        var muestra = new Producto("Muestra", "MUESTRA", 0m, 5m, categoria);
        var inactivo = new Producto("Retirado", "RETIRADO", 35m, 20m, categoria);
        v.Igual(true, inventario.AgregarProducto(producto), "Registro del producto");
        v.Igual(true, inventario.AgregarProducto(muestra), "Registro de muestra sin laboratorio");
        v.Igual(true, inventario.AgregarProducto(inactivo), "Registro del producto que se retira");
        v.Igual(true, inventario.DesactivarProducto(inactivo.Id), "Desactivación");
        var antes = DatosProducto.De(producto);

        var activos = CapturarSalida(inventario.MostrarInventario);
        v.Lineas(activos,
            $"ID: {producto.Id}", "SKU: PAR-001", "Nombre: Paracetamol 500 mg", "Nombre genérico: Paracetamol",
            "Código de barras: 000123", "Categoría: Analgésicos", "Laboratorio: Bayer", "Concentración: 500 mg",
            "Forma farmacéutica: Tableta", "Presentación: Caja de 20", "Precio de venta: 50.00", "Costo de referencia: 20.00",
            "Utilidad unitaria: 30.00", "Margen bruto: 59.99%", "Cantidad temporal: 8", "Estado: Activo",
            "SKU: MUESTRA", "Precio de venta: 0.00", "Margen bruto: N/D", "Nombre genérico: N/D");
        v.Igual(1, activos.Split(Environment.NewLine).Count(linea => linea.StartsWith("Laboratorio: ", StringComparison.Ordinal)), "Líneas de laboratorio");
        v.Igual(false, activos.Contains("SKU: RETIRADO", StringComparison.Ordinal), "Incluye inactivos por defecto");

        var todos = CapturarSalida(() => inventario.MostrarInventario(incluirInactivos: true));
        v.Lineas(todos, "SKU: PAR-001", "SKU: MUESTRA", "SKU: RETIRADO", "Estado: Inactivo");
        v.Estado(antes, DatosProducto.De(producto), "Producto después de mostrarlo");
    });
    pruebas.Probar("Presentación con margen fuera del rango decimal", "Un producto aceptado por el catálogo se puede presentar sin interrumpir el listado.", v =>
    {
        var inventario = new Inventario();
        var producto = NuevoProducto(precio: 1m, costo: decimal.MaxValue, sku: "MARGEN-EXTREMO");
        v.Igual(true, inventario.AgregarProducto(producto), "Registro con los montos aceptados");
        v.Igual(true, inventario.AgregarProducto(NuevoProducto(sku: "SIGUIENTE")), "Registro del siguiente producto");

        var salida = CapturarSalida(inventario.MostrarInventario);
        v.Lineas(salida, "SKU: MARGEN-EXTREMO", "SKU: SIGUIENTE");
    });
}

static void ProbarAlmacenes(EjecutorPruebas pruebas)
{
    pruebas.Probar("Construcción de un almacén", "Normaliza los textos y genera una identidad y fecha UTC.", v =>
    {
        var inicio = DateTimeOffset.UtcNow;
        var almacen = new Almacen("  norte  ", " Almacén Norte ", " Pasillo 2 ");
        v.Igual(("NORTE", "Almacén Norte", "Pasillo 2", true),
            (almacen.CodigoAlmacen, almacen.Nombre, almacen.Ubicacion, almacen.Activo), "Datos iniciales");
        v.Igual(false, almacen.Id == Guid.Empty, "ID vacío");
        v.Registro(almacen.FechaCreacion, inicio, "FechaCreacion");
        v.Igual<DateTimeOffset?>(null, almacen.FechaModificacion, "FechaModificacion");
    });
    pruebas.Probar("Ubicación opcional", "Conserva null cuando la ubicación se omite o se recibe vacía.", v =>
    {
        v.Igual<string?>(null, new Almacen("N", "Norte").Ubicacion, "Ubicación omitida");
        foreach (var (caso, ubicacion) in TextosInvalidos())
        {
            v.Igual<string?>(null, new Almacen("N", "Norte", ubicacion).Ubicacion, $"Ubicación {caso}");
        }
    });
    pruebas.Probar("Código y nombre inválidos", "El constructor y la edición rechazan cada argumento sin alterar el almacén.", v =>
    {
        var almacen = new Almacen("N", "Norte", "Piso 1");
        var antes = DatosAlmacen.De(almacen);
        foreach (var (caso, texto) in TextosInvalidos())
        {
            v.Lanza<ArgumentException>(() => new Almacen(texto!, "Norte"), "codigoAlmacen", caso);
            v.Lanza<ArgumentException>(() => new Almacen("N", texto!), "nombre", caso);
            v.Lanza<ArgumentException>(() => almacen.EditarInformacion(texto!, "Otro nombre", null), "codigoAlmacen", caso);
            v.Estado(antes, DatosAlmacen.De(almacen), "Después de rechazar el código");
            v.Lanza<ArgumentException>(() => almacen.EditarInformacion("OTRO", texto!, null), "nombre", caso);
            v.Estado(antes, DatosAlmacen.De(almacen), "Después de rechazar el nombre");
        }
    });
    pruebas.Probar("Edición y valores equivalentes", "Una edición efectiva conserva la identidad y una equivalente conserva la auditoría.", v =>
    {
        var almacen = new Almacen("N", "Norte", "Piso 1");
        var inicial = DatosAlmacen.De(almacen);
        almacen.EditarInformacion(" n ", " Norte ", " Piso 1 ");
        v.Estado(inicial, DatosAlmacen.De(almacen), "Edición equivalente inicial");

        var inicio = DateTimeOffset.UtcNow;
        almacen.EditarInformacion(" norte-02 ", " Almacén Norte ", " ");
        v.Registro(almacen.FechaModificacion, inicio);
        var editado = inicial with
        {
            Codigo = "NORTE-02", Nombre = "Almacén Norte", Ubicacion = null, Modificacion = almacen.FechaModificacion
        };
        v.Estado(editado, DatosAlmacen.De(almacen), "Edición efectiva");
        almacen.EditarInformacion("norte-02", "Almacén Norte ", null);
        v.Estado(editado, DatosAlmacen.De(almacen), "Edición equivalente");
    });
    pruebas.Probar("Baja lógica y reactivación", "Registra los cambios efectivos y conserva identidad, datos y auditoría al repetirlos.", v =>
    {
        var almacen = new Almacen("N", "Norte");
        var inicial = DatosAlmacen.De(almacen);
        almacen.Activar();
        v.Estado(inicial, DatosAlmacen.De(almacen), "Activación inicial");

        var inicio = DateTimeOffset.UtcNow;
        almacen.Desactivar();
        v.Registro(almacen.FechaModificacion, inicio);
        var inactivo = inicial with { Activo = false, Modificacion = almacen.FechaModificacion };
        v.Estado(inactivo, DatosAlmacen.De(almacen), "Baja");
        almacen.Desactivar();
        v.Estado(inactivo, DatosAlmacen.De(almacen), "Baja repetida");

        inicio = DateTimeOffset.UtcNow;
        almacen.Activar();
        v.Registro(almacen.FechaModificacion, inicio);
        var activo = inicial with { Modificacion = almacen.FechaModificacion };
        v.Estado(activo, DatosAlmacen.De(almacen), "Reactivación");
        almacen.Activar();
        v.Estado(activo, DatosAlmacen.De(almacen), "Reactivación repetida");
    });
}

static void ProbarLotes(EjecutorPruebas pruebas)
{
    pruebas.Probar("Construcción con número comercial y caducidad pasada", "Conserva la referencia, las mayúsculas y ceros del número y la fecha recibida.", v =>
    {
        var producto = ProductoConControl(requiereCaducidad: true);
        var caducidad = new DateOnly(2025, 6, 15);
        var inicio = DateTimeOffset.UtcNow;
        var lote = new Lote(producto, "  000Ab-1  ", caducidad);
        v.MismaReferencia(producto, lote.Producto, "Producto");
        v.Igual(("000Ab-1", (DateOnly?)caducidad, EstadoLote.Disponible), (lote.NumeroLote, lote.FechaCaducidad, lote.Estado), "Datos del lote");
        v.Igual(false, lote.Id == Guid.Empty, "ID vacío");
        v.Registro(lote.FechaCreacion, inicio, "FechaCreacion");
        v.Igual<DateTimeOffset?>(null, lote.FechaModificacion, "FechaModificacion");
    });
    pruebas.Probar("Producto y número de lote inválidos", "Rechaza producto nulo, control deshabilitado y números inválidos.", v =>
    {
        var producto = ProductoConControl();
        v.Lanza<ArgumentNullException>(() => new Lote(null!, "AB"), "producto");
        v.Lanza<ArgumentException>(() => new Lote(NuevoProducto(), "AB"), "producto");
        foreach (var (caso, numero) in TextosInvalidos())
        {
            v.Lanza<ArgumentException>(() => new Lote(producto, numero!), "numeroLote", caso);
        }
    });
    pruebas.Probar("Caducidad obligatoria u opcional", "Solo exige la fecha cuando el producto requiere control de caducidad.", v =>
    {
        var conCaducidad = ProductoConControl(requiereCaducidad: true);
        v.Lanza<ArgumentException>(() => new Lote(conCaducidad, "A"), "fechaCaducidad");
        var sinCaducidad = ProductoConControl();
        var loteSinFecha = new Lote(sinCaducidad, "B");
        v.Igual<DateOnly?>(null, loteSinFecha.FechaCaducidad, "Fecha omitida");
        var fecha = new DateOnly(2026, 6, 15);
        v.Igual<DateOnly?>(fecha, new Lote(sinCaducidad, "C", fecha).FechaCaducidad, "Fecha opcional");
    });
    pruebas.Probar("Vigencia inclusiva y disponibilidad", "La consulta usa la fecha recibida y deja intactos estado y auditoría.", v =>
    {
        var producto = ProductoConControl();
        var fecha = new DateOnly(2026, 6, 15);
        var lote = new Lote(producto, "A", fecha);
        var inicial = DatosLote.De(lote);
        foreach (var (referencia, caducado) in new[] { (fecha.AddDays(-1), false), (fecha, false), (fecha.AddDays(1), true) })
        {
            v.Igual(caducado, lote.EstaCaducado(referencia), $"Caducidad al {referencia:yyyy-MM-dd}");
            v.Igual(!caducado, lote.EstaDisponible(referencia), $"Disponibilidad al {referencia:yyyy-MM-dd}");
        }

        v.Estado(inicial, DatosLote.De(lote), "Después de consultar");
        var sinFecha = new Lote(producto, "B");
        v.Igual(false, sinFecha.EstaCaducado(DateOnly.MaxValue), "Caducidad sin fecha");
        v.Igual(true, sinFecha.EstaDisponible(fecha), "Disponible sin fecha");
        sinFecha.Bloquear();
        v.Igual(false, sinFecha.EstaDisponible(fecha), "Bloqueado sin fecha");
        sinFecha.Retirar();
        v.Igual(false, sinFecha.EstaDisponible(fecha), "Retirado sin fecha");
    });
    pruebas.Probar("Actualizar y quitar caducidad", "Registra cambios efectivos, admite null cuando es opcional y vuelve a validar el requisito.", v =>
    {
        var producto = ProductoConControl();
        var lote = new Lote(producto, "A");
        var inicial = DatosLote.De(lote);
        lote.ActualizarFechaCaducidad(null);
        v.Estado(inicial, DatosLote.De(lote), "Fecha equivalente inicial");

        var fecha = new DateOnly(2026, 6, 15);
        var inicio = DateTimeOffset.UtcNow;
        lote.ActualizarFechaCaducidad(fecha);
        v.Registro(lote.FechaModificacion, inicio);
        var conFecha = inicial with { Caducidad = fecha, Modificacion = lote.FechaModificacion };
        v.Estado(conFecha, DatosLote.De(lote), "Fecha nueva");
        lote.ActualizarFechaCaducidad(fecha);
        v.Estado(conFecha, DatosLote.De(lote), "Fecha nueva repetida");

        producto.ConfigurarControlInventario(true, true);
        v.Lanza<ArgumentException>(() => lote.ActualizarFechaCaducidad(null), "fechaCaducidad");
        v.Estado(conFecha, DatosLote.De(lote), "Después del rechazo");
        producto.ConfigurarControlInventario(true, false);
        inicio = DateTimeOffset.UtcNow;
        lote.ActualizarFechaCaducidad(null);
        v.Registro(lote.FechaModificacion, inicio);
        v.Estado(inicial with { Modificacion = lote.FechaModificacion }, DatosLote.De(lote), "Fecha retirada");
    });
    pruebas.Probar("Bloqueo y desbloqueo", "El estado solo cambia ante una transición efectiva y deja intacta la identidad.", v =>
    {
        var lote = new Lote(ProductoConControl(), "AB");
        var inicial = DatosLote.De(lote);
        lote.Desbloquear();
        v.Estado(inicial, DatosLote.De(lote), "Desbloqueo inicial");

        var inicio = DateTimeOffset.UtcNow;
        lote.Bloquear();
        v.Registro(lote.FechaModificacion, inicio);
        var bloqueado = inicial with { Estado = EstadoLote.Bloqueado, Modificacion = lote.FechaModificacion };
        v.Estado(bloqueado, DatosLote.De(lote), "Bloqueo");
        lote.Bloquear();
        v.Estado(bloqueado, DatosLote.De(lote), "Bloqueo repetido");

        inicio = DateTimeOffset.UtcNow;
        lote.Desbloquear();
        v.Registro(lote.FechaModificacion, inicio);
        var disponible = inicial with { Modificacion = lote.FechaModificacion };
        v.Estado(disponible, DatosLote.De(lote), "Desbloqueo");
        lote.Desbloquear();
        v.Estado(disponible, DatosLote.De(lote), "Desbloqueo repetido");
    });
    pruebas.Probar("Retiro terminal", "Permite retirar desde Disponible o Bloqueado y protege el lote y su auditoría después.", v =>
    {
        var producto = ProductoConControl();
        foreach (bool bloquearPrimero in new[] { false, true })
        {
            var lote = new Lote(producto, "AB");
            if (bloquearPrimero)
            {
                lote.Bloquear();
            }

            var antes = DatosLote.De(lote);
            var inicio = DateTimeOffset.UtcNow;
            lote.Retirar();
            v.Registro(lote.FechaModificacion, inicio);
            var retirado = antes with { Estado = EstadoLote.Retirado, Modificacion = lote.FechaModificacion };
            v.Estado(retirado, DatosLote.De(lote), "Retiro");
            lote.Retirar();
            v.Estado(retirado, DatosLote.De(lote), "Retiro repetido");
            v.Lanza<InvalidOperationException>(lote.Bloquear);
            v.Estado(retirado, DatosLote.De(lote), "Bloqueo rechazado");
            v.Lanza<InvalidOperationException>(lote.Desbloquear);
            v.Estado(retirado, DatosLote.De(lote), "Desbloqueo rechazado");
            v.Lanza<InvalidOperationException>(() => lote.ActualizarFechaCaducidad(new DateOnly(2026, 6, 15)));
            v.Estado(retirado, DatosLote.De(lote), "Edición rechazada");
        }
    });
}

static void ProbarInventarioAlmacenesYLotes(EjecutorPruebas pruebas)
{
    pruebas.Probar("Registrar almacenes con códigos únicos", "Rechaza referencias nulas y duplicados de ID o código en cualquier estado.", v =>
    {
        var inventario = new Inventario();
        var norte = new Almacen("NORTE", "Almacén Norte");
        var sur = new Almacen("SUR", "Almacén Sur");
        v.Lanza<ArgumentNullException>(() => inventario.AgregarAlmacen(null!), "almacen");
        v.Igual(true, inventario.AgregarAlmacen(norte), "Registro Norte");
        v.Igual(true, inventario.AgregarAlmacen(sur), "Registro Sur");
        v.Igual(false, inventario.AgregarAlmacen(norte), "Mismo ID");
        v.Igual(false, inventario.AgregarAlmacen(new Almacen(" norte ", "Duplicado")), "Código de almacén activo");
        v.Igual(true, inventario.DesactivarAlmacen(norte.Id), "Baja Norte");
        var antes = DatosAlmacen.De(norte);
        v.Igual(false, inventario.AgregarAlmacen(new Almacen(" norte ", "Duplicado")), "Código de almacén inactivo");
        v.Igual(2, inventario.ObtenerAlmacenes(incluirInactivos: true).Count, "Almacenes registrados");
        v.Estado(antes, DatosAlmacen.De(norte), "Almacén que reserva el código");
    });
    pruebas.Probar("Consultas y activación de almacenes", "Localiza inactivos, filtra por defecto y conserva las listas ya devueltas.", v =>
    {
        var inventario = new Inventario();
        var almacen = new Almacen("N", "Norte");
        v.Igual(true, inventario.AgregarAlmacen(almacen), "Registro");
        var activos = inventario.ObtenerAlmacenes();
        v.Igual(false, inventario.ActivarAlmacen(almacen.Id), "Activación repetida");
        v.Igual(true, inventario.DesactivarAlmacen(almacen.Id), "Baja");
        var inactivo = DatosAlmacen.De(almacen);
        v.Igual(false, inventario.DesactivarAlmacen(almacen.Id), "Baja repetida");
        v.Estado(inactivo, DatosAlmacen.De(almacen), "Después de la baja repetida");
        v.MismaReferencia(almacen, inventario.BuscarAlmacen(almacen.Id), "Búsqueda por ID");
        v.MismaReferencia(almacen, inventario.BuscarAlmacenPorCodigo(" n "), "Búsqueda por código");
        v.Igual<Almacen?>(null, inventario.BuscarAlmacen(Guid.Empty), "ID ausente");
        v.Igual<Almacen?>(null, inventario.BuscarAlmacenPorCodigo("AUSENTE"), "Código ausente");
        v.Igual(0, inventario.ObtenerAlmacenes().Count, "Activos");
        v.MismaReferencia(almacen, inventario.ObtenerAlmacenes(incluirInactivos: true).Single(), "Inactivos incluidos");
        v.MismaReferencia(almacen, activos.Single(), "Lista anterior");
        v.Igual(true, inventario.ActivarAlmacen(almacen.Id), "Reactivación");
        v.MismaReferencia(almacen, inventario.ObtenerAlmacenes().Single(), "Almacén reactivado");
    });
    pruebas.Probar("Editar almacenes y proteger códigos", "Admite el código propio y rechaza duplicados, argumentos inválidos e IDs ausentes.", v =>
    {
        var inventario = new Inventario();
        var norte = new Almacen("NORTE", "Almacén Norte");
        var sur = new Almacen("SUR", "Almacén Sur");
        v.Igual(true, inventario.AgregarAlmacen(norte), "Registro Norte");
        v.Igual(true, inventario.AgregarAlmacen(sur), "Registro Sur");
        v.Igual(true, inventario.DesactivarAlmacen(sur.Id), "Baja Sur");
        var antes = DatosAlmacen.De(norte);
        var antesSur = DatosAlmacen.De(sur);
        v.Igual(true, inventario.EditarAlmacen(norte.Id, " norte ", " Almacén Norte ", " "), "Edición equivalente");
        v.Igual(false, inventario.EditarAlmacen(norte.Id, " sur ", "Otro nombre", "Otra ubicación"), "Código ocupado");
        v.Lanza<ArgumentException>(() => inventario.EditarAlmacen(norte.Id, "N", " ", null), "nombre");
        foreach (var (caso, codigo) in TextosInvalidos())
        {
            v.Lanza<ArgumentException>(() => inventario.EditarAlmacen(norte.Id, codigo!, "Norte", null), "codigoAlmacen", caso);
            v.Lanza<ArgumentException>(() => inventario.BuscarAlmacenPorCodigo(codigo!), "codigoAlmacen", caso);
        }

        v.Estado(antes, DatosAlmacen.De(norte), "Almacén original");
        v.Estado(antesSur, DatosAlmacen.De(sur), "Almacén inactivo");
        v.Igual(false, inventario.EditarAlmacen(Guid.Empty, "A", "Ausente", null), "Edición ausente");
        v.Igual(false, inventario.ActivarAlmacen(Guid.Empty), "Activación ausente");
        v.Igual(false, inventario.DesactivarAlmacen(Guid.Empty), "Desactivación ausente");
        v.Igual(true, inventario.EditarAlmacen(norte.Id, " n-02 ", " Almacén Norte 2 ", " Pasillo A "), "Cambio de código");
        v.Estado(antes with { Codigo = "N-02", Nombre = "Almacén Norte 2", Ubicacion = "Pasillo A", Modificacion = norte.FechaModificacion },
            DatosAlmacen.De(norte), "Edición aceptada");
        v.Igual<Almacen?>(null, inventario.BuscarAlmacenPorCodigo("NORTE"), "Código anterior");
        v.MismaReferencia(norte, inventario.BuscarAlmacenPorCodigo("n-02"), "Código nuevo");
    });
    pruebas.Probar("Alta de lotes según el producto vigente", "Exige la instancia registrada, activa y con la configuración de control vigente.", v =>
    {
        var inventario = new Inventario();
        var producto = ProductoConControl();
        var lote = new Lote(producto, "PENDIENTE");
        var antes = DatosLote.De(lote);
        v.Lanza<ArgumentNullException>(() => inventario.AgregarLote(null!), "lote");
        v.Igual(false, inventario.AgregarLote(lote), "Producto sin registrar");
        v.Igual(true, inventario.AgregarProducto(producto), "Registro del producto");

        v.Igual(true, inventario.DesactivarProducto(producto.Id), "Baja del producto");
        v.Igual(false, inventario.AgregarLote(lote), "Producto inactivo");
        v.Igual(true, inventario.ActivarProducto(producto.Id), "Reactivación");
        v.Igual(true, inventario.ConfigurarControlInventario(producto.Id, false, false), "Deshabilitar controles");
        v.Igual(false, inventario.AgregarLote(lote), "Producto sin control de lote");
        v.Igual(true, inventario.ConfigurarControlInventario(producto.Id, true, true), "Habilitar caducidad");
        v.Igual(false, inventario.AgregarLote(lote), "Fecha antes opcional que ahora es obligatoria");
        v.Igual(0, inventario.ObtenerLotesPorProducto(producto.Id).Count, "Lotes después de los rechazos");
        v.Estado(antes, DatosLote.De(lote), "Lote rechazado");

        var caducado = new Lote(producto, "VENCIDO", new DateOnly(2025, 6, 15));
        v.Igual(true, inventario.AgregarLote(caducado), "Alta con caducidad pasada");
        v.Igual(true, caducado.EstaCaducado(new DateOnly(2026, 6, 15)), "Caducado en la fecha de referencia");
    });
    pruebas.Probar("Unicidad del lote por producto", "Reserva números de lotes disponibles, bloqueados o retirados y permite repetirlos en otro producto.", v =>
    {
        var inventario = new Inventario();
        var producto = ProductoConControl();
        var otro = ProductoConControl("IBU-001");
        v.Igual(true, inventario.AgregarProducto(producto), "Primer producto");
        v.Igual(true, inventario.AgregarProducto(otro), "Segundo producto");
        var lote = new Lote(producto, "  000Ab  ");
        var duplicado = new Lote(producto, "000aB");
        v.Igual(true, inventario.AgregarLote(lote), "Registro");
        v.Igual(false, inventario.AgregarLote(lote), "Registro del mismo ID");
        v.Igual(false, inventario.AgregarLote(duplicado), "Número disponible ocupado");
        v.Igual(true, inventario.BloquearLote(lote.Id), "Bloqueo");
        v.Igual(false, inventario.AgregarLote(duplicado), "Número bloqueado ocupado");
        v.Igual(true, inventario.RetirarLote(lote.Id), "Retiro");
        v.Igual(false, inventario.AgregarLote(duplicado), "Número retirado ocupado");

        var homonimo = new Lote(otro, "000AB");
        v.Igual(true, inventario.AgregarLote(homonimo), "Mismo número en otro producto");
        v.Igual("000Ab", lote.NumeroLote, "Número original");
        v.MismaReferencia(lote, inventario.BuscarLote(lote.Id), "Lote retirado por ID");
        v.MismaReferencia(lote, inventario.BuscarLotePorNumero(producto.Id, "  000ab "), "Lote retirado por número");
        v.MismaReferencia(homonimo, inventario.BuscarLotePorNumero(otro.Id, "000ab"), "Número del segundo producto");
        v.Igual<Lote?>(null, inventario.BuscarLote(duplicado.Id), "Lote duplicado ausente");
        v.MismaReferencia(lote, inventario.ObtenerLotesPorProducto(producto.Id).Single(), "Lotes del primer producto");
    });
    pruebas.Probar("Consultas de lotes por producto", "Valida el número, devuelve resultados independientes y conserva las referencias.", v =>
    {
        var inventario = new Inventario();
        var producto = ProductoConControl();
        v.Igual(true, inventario.AgregarProducto(producto), "Producto");
        var primero = new Lote(producto, "A");
        var segundo = new Lote(producto, "B");
        v.Igual(true, inventario.AgregarLote(primero), "Primer lote");
        var copia = inventario.ObtenerLotesPorProducto(producto.Id);
        v.Igual(true, inventario.AgregarLote(segundo), "Segundo lote");
        v.MismaReferencia(primero, copia.Single(), "Consulta anterior");
        v.Igual(2, inventario.ObtenerLotesPorProducto(producto.Id).Count, "Consulta actual");
        v.Igual(0, inventario.ObtenerLotesPorProducto(Guid.Empty).Count, "Consulta sin producto");
        v.Igual<Lote?>(null, inventario.BuscarLote(Guid.Empty), "ID inexistente");
        v.Igual<Lote?>(null, inventario.BuscarLotePorNumero(producto.Id, "AUSENTE"), "Número inexistente");
        v.Igual<Lote?>(null, inventario.BuscarLotePorNumero(Guid.Empty, "A"), "Número de otro producto");
        foreach (var (caso, numero) in TextosInvalidos())
        {
            v.Lanza<ArgumentException>(() => inventario.BuscarLotePorNumero(producto.Id, numero!), "numeroLote", caso);
        }
    });
    pruebas.Probar("Modificar lotes mediante Inventario", "Delega cambios y excepciones y devuelve false cuando el lote está ausente.", v =>
    {
        var inventario = new Inventario();
        var producto = ProductoConControl(requiereCaducidad: true);
        var fecha = new DateOnly(2026, 6, 15);
        var lote = new Lote(producto, "A", fecha);
        v.Igual(true, inventario.AgregarProducto(producto), "Producto registrado");
        v.Igual(true, inventario.AgregarLote(lote), "Lote registrado");
        v.Igual(false, inventario.BloquearLote(Guid.Empty), "Bloqueo ausente");
        v.Igual(false, inventario.DesbloquearLote(Guid.Empty), "Desbloqueo ausente");
        v.Igual(false, inventario.RetirarLote(Guid.Empty), "Retiro ausente");
        v.Igual(false, inventario.ActualizarFechaCaducidadLote(Guid.Empty, fecha), "Edición ausente");
        var antes = DatosLote.De(lote);
        v.Lanza<ArgumentException>(() => inventario.ActualizarFechaCaducidadLote(lote.Id, null), "fechaCaducidad");
        v.Estado(antes, DatosLote.De(lote), "Después de rechazar fecha nula");
        v.Igual(true, inventario.BloquearLote(lote.Id), "Bloqueo delegado");
        v.Igual(EstadoLote.Bloqueado, lote.Estado, "Estado");
        v.Igual(true, inventario.ActualizarFechaCaducidadLote(lote.Id, fecha.AddDays(1)), "Edición de lote bloqueado");
        v.Igual<DateOnly?>(fecha.AddDays(1), lote.FechaCaducidad, "Fecha actualizada");
        v.Igual(true, inventario.DesbloquearLote(lote.Id), "Desbloqueo delegado");
        v.Igual(EstadoLote.Disponible, lote.Estado, "Estado");
        v.Igual(true, inventario.RetirarLote(lote.Id), "Retiro delegado");
        v.Igual(EstadoLote.Retirado, lote.Estado, "Estado");
        var retirado = DatosLote.De(lote);
        v.Igual(true, inventario.RetirarLote(lote.Id), "Retiro equivalente");
        v.Lanza<InvalidOperationException>(() => inventario.BloquearLote(lote.Id));
        v.Lanza<InvalidOperationException>(() => inventario.DesbloquearLote(lote.Id));
        v.Lanza<InvalidOperationException>(() => inventario.ActualizarFechaCaducidadLote(lote.Id, null));
        v.Estado(retirado, DatosLote.De(lote), "Lote retirado");
    });
    pruebas.Probar("Configurar controles con lotes registrados", "Conserva el estado ante rechazos y admite el control de caducidad cuando los lotes no retirados tienen fecha.", v =>
    {
        var inventario = new Inventario();
        var producto = ProductoConControl();
        var otro = NuevoProducto(sku: "IBU-001");
        var pendiente = new Lote(producto, "A");
        var fecha = new DateOnly(2026, 6, 15);
        var conFecha = new Lote(producto, "B", fecha);
        v.Igual(true, inventario.AgregarProducto(producto), "Producto con lotes");
        v.Igual(true, inventario.AgregarProducto(otro), "Producto sin lotes");
        v.Igual(true, inventario.AgregarLote(pendiente), "Lote sin fecha");
        v.Igual(true, inventario.AgregarLote(conFecha), "Lote con fecha");
        v.Igual(true, inventario.RetirarLote(conFecha.Id), "Retirar lote con fecha");
        var antes = DatosProducto.De(producto);
        var antesPendiente = DatosLote.De(pendiente);
        var antesRetirado = DatosLote.De(conFecha);

        v.Lanza<InvalidOperationException>(() => inventario.ConfigurarControlInventario(producto.Id, false, false));
        v.Estado(antes, DatosProducto.De(producto), "Después de rechazar deshabilitar lotes");
        v.Lanza<ArgumentException>(() => inventario.ConfigurarControlInventario(producto.Id, false, true), "requiereControlLote");
        v.Estado(antes, DatosProducto.De(producto), "Después de rechazar una combinación inválida");
        v.Lanza<InvalidOperationException>(() => inventario.ConfigurarControlInventario(producto.Id, true, true));
        v.Estado(antes, DatosProducto.De(producto), "Después de rechazar habilitar caducidad");
        v.Estado(antesPendiente, DatosLote.De(pendiente), "Lote pendiente");
        v.Estado(antesRetirado, DatosLote.De(conFecha), "Lote retirado");

        v.Igual(true, inventario.ActualizarFechaCaducidadLote(pendiente.Id, fecha), "Completar fecha");
        var inicio = DateTimeOffset.UtcNow;
        v.Igual(true, inventario.ConfigurarControlInventario(producto.Id, true, true), "Habilitar caducidad con fechas completas");
        v.Cambio(producto, antes with { RequiereControlCaducidad = true }, inicio);
        v.Igual(true, inventario.ConfigurarControlInventario(otro.Id, true, true), "Configurar producto independiente");
        v.Igual(true, inventario.ConfigurarControlInventario(otro.Id, false, false), "Deshabilitar controles sin lotes");
    });
    pruebas.Probar("Control de caducidad con un lote retirado sin fecha", "El retiro mantiene el registro histórico y permite habilitar el control de caducidad.", v =>
    {
        var inventario = new Inventario();
        var producto = ProductoConControl();
        var lote = new Lote(producto, "RETIRADO");
        v.Igual(true, inventario.AgregarProducto(producto), "Producto");
        v.Igual(true, inventario.AgregarLote(lote), "Lote");
        v.Igual(true, inventario.RetirarLote(lote.Id), "Retiro");
        var antes = DatosProducto.De(producto);
        var antesLote = DatosLote.De(lote);
        v.Lanza<InvalidOperationException>(() => inventario.ConfigurarControlInventario(producto.Id, false, false));
        v.Estado(antes, DatosProducto.De(producto), "Producto después del rechazo");

        var inicio = DateTimeOffset.UtcNow;
        v.Igual(true, inventario.ConfigurarControlInventario(producto.Id, true, true), "Habilitar control de caducidad");
        v.Cambio(producto, antes with { RequiereControlCaducidad = true }, inicio);
        v.Estado(antesLote, DatosLote.De(lote), "Lote retirado sin fecha");
    });
    foreach (var estado in new[] { EstadoLote.Disponible, EstadoLote.Bloqueado })
    {
        pruebas.Probar($"Control de caducidad con un lote {estado} sin fecha",
            "El lote impide habilitar caducidad hasta completar su fecha, aunque haya un lote retirado sin fecha.", v =>
        {
            var inventario = new Inventario();
            var producto = ProductoConControl();
            var retirado = new Lote(producto, "RETIRADO");
            var pendiente = new Lote(producto, "PENDIENTE");
            v.Igual(true, inventario.AgregarProducto(producto), "Producto");
            v.Igual(true, inventario.AgregarLote(retirado), "Registro del lote histórico");
            v.Igual(true, inventario.RetirarLote(retirado.Id), "Retiro");
            v.Igual(true, inventario.AgregarLote(pendiente), "Registro del lote pendiente");
            if (estado == EstadoLote.Bloqueado)
            {
                v.Igual(true, inventario.BloquearLote(pendiente.Id), "Bloqueo");
            }

            v.Igual(estado, pendiente.Estado, "Estado del lote pendiente");
            var antes = DatosProducto.De(producto);
            var antesPendiente = DatosLote.De(pendiente);
            var antesRetirado = DatosLote.De(retirado);
            v.Lanza<InvalidOperationException>(() => inventario.ConfigurarControlInventario(producto.Id, true, true));
            v.Estado(antes, DatosProducto.De(producto), "Producto después del rechazo");
            v.Estado(antesPendiente, DatosLote.De(pendiente), "Lote pendiente después del rechazo");
            v.Estado(antesRetirado, DatosLote.De(retirado), "Lote retirado después del rechazo");

            var fecha = new DateOnly(2026, 6, 15);
            v.Igual(true, inventario.ActualizarFechaCaducidadLote(pendiente.Id, fecha), "Completar fecha requerida");
            var pendienteConFecha = DatosLote.De(pendiente);
            var inicio = DateTimeOffset.UtcNow;
            v.Igual(true, inventario.ConfigurarControlInventario(producto.Id, true, true), "Habilitar control de caducidad");
            v.Cambio(producto, antes with { RequiereControlCaducidad = true }, inicio);
            v.Estado(pendienteConFecha, DatosLote.De(pendiente), "Lote con fecha");
            v.Estado(antesRetirado, DatosLote.De(retirado), "Lote retirado sin fecha");
        });
    }
}

static void ProbarIntegracionAlmacenesYLotes(EjecutorPruebas pruebas)
{
    pruebas.Probar("Farmacia con tres almacenes, dos productos y tres lotes", "Coordina altas, consultas, vigencia, bloqueo y baja lógica.", v =>
    {
        var inventario = new Inventario();
        var norte = new Almacen("N", "Almacén Norte");
        var sur = new Almacen("S", "Almacén Sur");
        var oeste = new Almacen("O", "Almacén Oeste");
        foreach (var almacen in new[] { norte, sur, oeste })
        {
            v.Igual(true, inventario.AgregarAlmacen(almacen), $"Registro {almacen.Nombre}");
        }

        var primero = ProductoConControl(requiereCaducidad: true);
        var segundo = new Producto("Ibuprofeno", "IBU-001", 50m, 30m, primero.Categoria);
        v.Igual(true, inventario.AgregarProducto(primero), "Primer producto");
        v.Igual(true, inventario.AgregarProducto(segundo), "Segundo producto");
        v.Igual(true, inventario.ConfigurarControlInventario(segundo.Id, true, false), "Control de lote del segundo producto");
        var referencia = new DateOnly(2026, 6, 15);
        var vigente = new Lote(primero, "A-01", referencia.AddDays(1));
        var caducado = new Lote(primero, "A-02", referencia.AddDays(-1));
        var bloqueado = new Lote(segundo, "A-01");
        foreach (var lote in new[] { vigente, caducado, bloqueado })
        {
            v.Igual(true, inventario.AgregarLote(lote), $"Registro {lote.Producto.SKU}/{lote.NumeroLote}");
        }

        v.Igual(true, inventario.BloquearLote(bloqueado.Id), "Bloquear");
        v.Igual(true, vigente.EstaDisponible(referencia), "Lote vigente");
        v.Igual(true, caducado.EstaCaducado(referencia), "Lote caducado");
        v.Igual(false, caducado.EstaDisponible(referencia), "Disponibilidad del lote caducado");
        v.Igual(EstadoLote.Disponible, caducado.Estado, "Estado administrativo del lote caducado");
        v.Igual(EstadoLote.Bloqueado, bloqueado.Estado, "Estado administrativo del lote bloqueado");
        v.Igual(false, bloqueado.EstaDisponible(referencia), "Disponibilidad del lote bloqueado");
        v.MismaReferencia(vigente, inventario.BuscarLotePorNumero(primero.Id, " a-01 "), "Número del primer producto");
        v.MismaReferencia(bloqueado, inventario.BuscarLotePorNumero(segundo.Id, "a-01"), "Número del segundo producto");
        v.Igual(2, inventario.ObtenerLotesPorProducto(primero.Id).Count, "Lotes del primer producto");
        v.Igual(1, inventario.ObtenerLotesPorProducto(segundo.Id).Count, "Lotes del segundo producto");
        v.Igual((0, 0), (primero.Cantidad, segundo.Cantidad), "Stock de ambos productos");
        v.Igual(true, inventario.DesactivarAlmacen(oeste.Id), "Baja del Oeste");
        v.Igual(2, inventario.ObtenerAlmacenes().Count, "Almacenes activos");
        v.Igual(3, inventario.ObtenerAlmacenes(incluirInactivos: true).Count, "Almacenes registrados");
        v.MismaReferencia(oeste, inventario.BuscarAlmacenPorCodigo(" o "), "Almacén Oeste inactivo");
    });
}

static Producto ProductoConControl(string sku = "PAR-001", bool requiereCaducidad = false)
{
    var producto = NuevoProducto(sku: sku);
    producto.ConfigurarControlInventario(true, requiereCaducidad);
    return producto;
}

static Producto NuevoProducto(int cantidad = 0, decimal precio = 35m, decimal costo = 20m, string sku = "PAR-001")
{
    return new Producto("Paracetamol", sku, precio, costo, new Categoria("Analgésicos"), new Laboratorio("Bayer"), cantidad);
}

static (string Caso, string? Valor)[] TextosInvalidos()
{
    return [("nulo", null), ("vacío", ""), ("en blanco", " \t ")];
}

static void ProbarCatalogo(EjecutorPruebas pruebas, string nombre, string esperado,
    Action<Comprobaciones, Inventario, Producto, Producto> verificar, bool registrarProducto = true)
{
    pruebas.Probar(nombre, esperado, v =>
    {
        var inventario = new Inventario();
        var producto = NuevoProducto(cantidad: 10);
        var control = new Producto("Ibuprofeno", "IBU-001", 50m, 30m, new Categoria("Otros"), new Laboratorio("Pfizer"), 5);
        var estadoControl = DatosProducto.De(control);
        v.Igual(true, inventario.AgregarProducto(control), "Preparación del producto de control");
        if (registrarProducto)
        {
            v.Igual(true, inventario.AgregarProducto(producto), "Preparación del producto de prueba");
        }

        verificar(v, inventario, producto, control);

        v.MismaReferencia(producto, inventario.BuscarProducto(producto.Id), "Producto localizado por ID");
        v.MismaReferencia(control, inventario.BuscarProducto(control.Id), "Referencia del control");
        v.Estado(estadoControl, DatosProducto.De(control), "Estado del control");
        v.Igual<Producto?>(null, inventario.BuscarProducto(Guid.Empty), "ID ausente después de la operación");
    });
}

static string CapturarSalida(Action mostrar)
{
    var salidaAnterior = Console.Out;
    var culturaAnterior = CultureInfo.CurrentCulture;
    using var salida = new StringWriter(CultureInfo.InvariantCulture);
    try
    {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        Console.SetOut(salida);
        mostrar();
        return salida.ToString();
    }
    finally
    {
        Console.SetOut(salidaAnterior);
        CultureInfo.CurrentCulture = culturaAnterior;
    }
}

sealed class EjecutorPruebas
{
    private int numeroModulo;
    private (int Ejecutadas, int Aprobadas) modulo;
    private (int Ejecutadas, int Aprobadas) total;

    public void Modulo(string nombre, Action<EjecutorPruebas> ejecutar)
    {
        numeroModulo++;
        modulo = (0, 0);
        Console.WriteLine($"\n=== {numeroModulo:00}. {nombre} ===");
        ejecutar(this);
        Console.WriteLine(Resumen($"Resumen de {nombre}", modulo));
        total.Ejecutadas += modulo.Ejecutadas;
        total.Aprobadas += modulo.Aprobadas;
    }

    public void Probar(string nombre, string esperado, Action<Comprobaciones> verificar)
    {
        modulo.Ejecutadas++;
        var comprobaciones = new Comprobaciones();
        Console.WriteLine($"\n  {numeroModulo:00}.{modulo.Ejecutadas:00} {nombre}");
        Console.WriteLine($"    Esperado | {esperado}");

        try
        {
            verificar(comprobaciones);
        }
        catch (Exception excepcion)
        {
            EscribirResultado(comprobaciones);
            Console.WriteLine("    Veredicto | FALLIDA");
            Console.WriteLine($"    Diagnóstico | {excepcion}");
            return;
        }

        modulo.Aprobadas++;
        EscribirResultado(comprobaciones);
        Console.WriteLine("    Veredicto | APROBADA");
    }

    public int Resumir()
    {
        Console.WriteLine($"\n{Resumen("Resumen general", total)}");
        return total.Ejecutadas == total.Aprobadas ? 0 : 1;
    }

    private static void EscribirResultado(Comprobaciones comprobaciones)
    {
        string resultado = comprobaciones.Resultados.Count == 0
            ? "La ejecución se interrumpió antes de obtener resultados."
            : string.Join(" | ", comprobaciones.Resultados);
        Console.WriteLine($"    Obtenido | {resultado}");
    }

    private static string Resumen(string etiqueta, (int Ejecutadas, int Aprobadas) cuenta)
    {
        int fallidas = cuenta.Ejecutadas - cuenta.Aprobadas;
        return $"{etiqueta} | {cuenta.Ejecutadas} ejecutadas | {cuenta.Aprobadas} aprobadas | {fallidas} fallidas";
    }
}

sealed class Comprobaciones
{
    private readonly List<string> resultados = new();

    public IReadOnlyList<string> Resultados => resultados;

    public void Igual<T>(T esperado, T obtenido, string campo)
    {
        resultados.Add($"{campo} = {Formatear(obtenido)}");
        if (!EqualityComparer<T>.Default.Equals(esperado, obtenido))
        {
            throw new InvalidOperationException($"{campo}. Se esperaba {Formatear(esperado)} y se obtuvo {Formatear(obtenido)}.");
        }
    }

    public void Estado<T>(T esperado, T obtenido, string entidad)
    {
        bool coincide = EqualityComparer<T>.Default.Equals(esperado, obtenido);
        resultados.Add(coincide ? $"{entidad} coincide con la instantánea esperada" : $"{entidad} difiere de la instantánea esperada");
        if (!coincide)
        {
            throw new InvalidOperationException($"{entidad}. Estado esperado\n{esperado}\nEstado obtenido\n{obtenido}");
        }
    }

    public void MismaReferencia(EntidadBase? esperada, EntidadBase? obtenida, string campo)
    {
        bool coincide = ReferenceEquals(esperada, obtenida);
        resultados.Add(coincide ? $"{campo} conserva su referencia" : $"{campo} contiene otra referencia");
        if (!coincide)
        {
            throw new InvalidOperationException($"{campo}. ID esperado {esperada?.Id}, ID obtenido {obtenida?.Id}. Se requiere la misma instancia.");
        }
    }

    public void Lanza<T>(Action operacion, string? parametro = null, string? contexto = null) where T : Exception
    {
        var etiqueta = contexto is null ? "Excepción" : $"Excepción para {contexto}";
        try
        {
            operacion();
        }
        catch (T excepcion) when (excepcion.GetType() == typeof(T))
        {
            var argumento = (excepcion as ArgumentException)?.ParamName;
            resultados.Add($"{etiqueta} = {excepcion.GetType().Name}" + (argumento is null ? "" : $" ({argumento})"));
            if (parametro is not null)
            {
                Igual(parametro, argumento, "Parámetro");
            }

            return;
        }

        resultados.Add($"{etiqueta} = ninguna");
        throw new InvalidOperationException($"Se esperaba {typeof(T).Name} y la llamada terminó sin excepción.");
    }

    public void Cerca(decimal esperado, decimal? obtenido, decimal tolerancia, string campo)
    {
        resultados.Add($"{campo} = {Formatear(obtenido)}");
        if (obtenido is not decimal valor || Math.Abs(valor - esperado) > tolerancia)
        {
            throw new InvalidOperationException($"{campo}. Se esperaba {esperado} con tolerancia {tolerancia} y se obtuvo {Formatear(obtenido)}.");
        }
    }

    public void Registro(DateTimeOffset? fecha, DateTimeOffset inicio, string campo = "FechaModificacion")
    {
        var fin = DateTimeOffset.UtcNow;
        resultados.Add($"{campo} = {Formatear(fecha)}");
        if (fecha is not DateTimeOffset registrada || registrada.Offset != TimeSpan.Zero || registrada < inicio || registrada > fin)
        {
            throw new InvalidOperationException($"{campo}. Se esperaba una marca UTC entre {inicio:O} y {fin:O}.");
        }
    }

    public void Cambio(Producto producto, DatosProducto esperado, DateTimeOffset inicio)
    {
        Registro(producto.FechaModificacion, inicio);
        Estado(esperado with { FechaModificacion = producto.FechaModificacion }, DatosProducto.De(producto), "Producto");
    }

    public void Lineas(string salida, params string[] esperadas)
    {
        var lineas = salida.Split(Environment.NewLine);
        foreach (string esperada in esperadas)
        {
            if (!lineas.Contains(esperada, StringComparer.Ordinal))
            {
                throw new InvalidOperationException($"Falta la línea «{esperada}». Salida capturada\n{salida}");
            }

            resultados.Add(esperada);
        }
    }

    private static string Formatear(object? valor) => valor switch
    {
        null => "null",
        bool booleano => booleano ? "true" : "false",
        string texto => $"«{texto}»",
        DateTimeOffset fecha => fecha.ToString("O", CultureInfo.InvariantCulture),
        _ => valor.ToString() ?? string.Empty
    };
}

sealed record DatosCategoria(Guid Id, DateTimeOffset FechaCreacion, DateTimeOffset? FechaModificacion,
    string Nombre, string? Descripcion, bool Activo)
{
    public static DatosCategoria De(Categoria categoria)
    {
        return new DatosCategoria(categoria.Id, categoria.FechaCreacion, categoria.FechaModificacion,
            categoria.Nombre, categoria.Descripcion, categoria.Activo);
    }
}

sealed record DatosLaboratorio(Guid Id, DateTimeOffset FechaCreacion, DateTimeOffset? FechaModificacion,
    string Nombre, bool Activo)
{
    public static DatosLaboratorio De(Laboratorio laboratorio)
    {
        return new DatosLaboratorio(laboratorio.Id, laboratorio.FechaCreacion, laboratorio.FechaModificacion,
            laboratorio.Nombre, laboratorio.Activo);
    }
}

sealed record DatosAlmacen(Guid Id, DateTimeOffset Creacion, DateTimeOffset? Modificacion,
    string Codigo, string Nombre, string? Ubicacion, bool Activo)
{
    public static DatosAlmacen De(Almacen almacen)
    {
        return new DatosAlmacen(almacen.Id, almacen.FechaCreacion, almacen.FechaModificacion,
            almacen.CodigoAlmacen, almacen.Nombre, almacen.Ubicacion, almacen.Activo);
    }
}

sealed record DatosLote(Guid Id, DateTimeOffset Creacion, DateTimeOffset? Modificacion,
    Guid IdProducto, string Numero, DateOnly? Caducidad, EstadoLote Estado)
{
    public static DatosLote De(Lote lote)
    {
        return new DatosLote(lote.Id, lote.FechaCreacion, lote.FechaModificacion,
            lote.Producto.Id, lote.NumeroLote, lote.FechaCaducidad, lote.Estado);
    }
}

sealed record DatosProducto(
    Guid Id,
    DateTimeOffset FechaCreacion,
    DateTimeOffset? FechaModificacion,
    string Nombre,
    string? NombreGenerico,
    string? Descripcion,
    string SKU,
    string? CodigoBarras,
    DatosCategoria Categoria,
    DatosLaboratorio? Laboratorio,
    string? Concentracion,
    string? FormaFarmaceutica,
    string? Presentacion,
    bool RequiereControlLote,
    bool RequiereControlCaducidad,
    decimal PrecioVenta,
    decimal CostoReferencia,
    decimal UtilidadUnitaria,
    decimal? MargenBruto,
    int Cantidad,
    bool Activo)
{
    public static DatosProducto De(Producto producto)
    {
        return new DatosProducto(producto.Id, producto.FechaCreacion, producto.FechaModificacion, producto.Nombre,
            producto.NombreGenerico, producto.Descripcion, producto.SKU, producto.CodigoBarras,
            DatosCategoria.De(producto.Categoria),
            producto.Laboratorio is { } laboratorio ? DatosLaboratorio.De(laboratorio) : null,
            producto.Concentracion, producto.FormaFarmaceutica, producto.Presentacion,
            producto.RequiereControlLote, producto.RequiereControlCaducidad, producto.PrecioVenta, producto.CostoReferencia,
            producto.UtilidadUnitaria, producto.MargenBruto, producto.Cantidad, producto.Activo);
    }
}
