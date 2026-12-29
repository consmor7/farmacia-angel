# Farmacia Ángel

## Descripción del proyecto

Farmacia Ángel es un sistema de administración de inventario para una farmacia pequeña. Se desarrolla con C# y .NET como proyecto de aprendizaje y aplicación práctica de ingeniería de software. El alcance actual abarca los catálogos de productos, almacenes y lotes, además del registro básico de entradas de stock en memoria.

## Objetivos

- Sustituir progresivamente la administración manual del inventario mediante Excel.
- Aplicar los principios de la programación orientada a objetos al modelado del dominio.
- Implementar reglas de negocio que protejan la integridad de los datos.
- Construir una arquitectura mantenible y escalable a medida que crezca el alcance.
- Practicar el desarrollo incremental asistido por inteligencia artificial, con supervisión humana.

## Stack tecnológico actual

- **Aplicación** — C#, .NET 10 y ejecución en consola.
- **Datos** — Colecciones en memoria y consultas con LINQ.
- **Control de versiones** — Git y GitHub.
- **Verificación** — Pruebas funcionales automatizadas mediante un ejecutor de consola.

Las etapas futuras contemplan una API con ASP.NET Core, persistencia relacional mediante Entity Framework Core, un frontend y el despliegue de la aplicación.

## Arquitectura y estructura actual

El proyecto de consola reúne las entidades del dominio, el servicio de inventario y el ejecutor de pruebas.

| Componente | Responsabilidad |
| --- | --- |
| `EntidadBase` | Proporciona un identificador `Guid` y registra las fechas de creación y modificación en UTC. |
| `Laboratorio` | Valida y permite editar el nombre del laboratorio. Gestiona su activación y desactivación. |
| `Categoria` | Administra el nombre, la descripción opcional y el estado de una categoría de productos. |
| `Producto` | Encapsula los datos comerciales, farmacéuticos y financieros, sus relaciones, la configuración de controles y el stock temporal. |
| `Almacen` | Normaliza el código, nombre y ubicación y gestiona su activación y desactivación. |
| `Lote` y `EstadoLote` | Identifican un lote de producto, gestionan sus estados administrativos y calculan la vigencia a partir de una fecha de referencia. |
| `Inventario` | Mantiene los catálogos en memoria, comprueba la unicidad y coordina las operaciones y reglas que involucran a más de una entidad. |
| `Program` | Es el punto de entrada de la aplicación. Ejecuta y reporta la batería de pruebas funcionales por módulo. |

```text
farmacia-angel/
├── .gitignore
├── README.md
└── farmacia-angel.console/
    ├── Almacen.cs
    ├── Categoria.cs
    ├── EntidadBase.cs
    ├── EstadoLote.cs
    ├── Inventario.cs
    ├── Laboratorio.cs
    ├── Lote.cs
    ├── Producto.cs
    ├── Program.cs
    └── farmacia-angel.console.csproj
```

## Funcionalidades implementadas

- Alta de productos con comprobación de ID y SKU duplicados. Los productos inactivos conservan su SKU.
- Búsqueda por ID o SKU normalizado y listado de productos activos, con opción de incluir los inactivos.
- Edición de datos comerciales y farmacéuticos, cambio de categoría y asignación o retiro del laboratorio opcional.
- Actualización del precio de venta y el costo de referencia. Cálculo de utilidad unitaria y margen bruto, con `N/D` en el listado cuando el margen no está disponible.
- Configuración del control de lote y de caducidad. El control de caducidad requiere habilitar el control de lote.
- Registro de entradas de stock positivas para productos activos, con protección contra desbordamiento.
- Desactivación y reactivación de productos, conservando su identidad y sus existencias.
- Alta, edición y baja lógica de almacenes con códigos únicos. Las consultas de colección incluyen los almacenes activos por defecto.
- Registro de lotes para productos activos con control de lote. El número se conserva como texto y es único por producto incluso tras retirar el lote.
- Consulta de vigencia con fecha inclusiva y transiciones entre Disponible, Bloqueado y Retirado. El retiro es terminal y la caducidad se calcula en cada consulta.
- Protección de los controles de producto desde `Inventario`. Habilitar el control de caducidad exige fecha en cada lote disponible o bloqueado. Los lotes retirados quedan exentos de ese requisito y siguen contando como registros históricos que impiden desactivar el control de lotes.

## Roadmap

1. **Fundamentos de C# y POO** — Completada.
2. **Modelado del dominio**
   - **2.1 Catálogo de productos** — Completado.
   - **2.2 Almacenes y lotes** — Completado.
   - **2.3 Motor de existencias** — Pendiente.
   - **2.4 Movimientos de inventario** — Pendiente.
   - **2.5 Integración final del dominio** — Pendiente.
3. **ASP.NET Core Web API** — Planificada.
4. **Entity Framework Core y base de datos relacional** — Planificada.
5. **Frontend y despliegue** — Planificada.

## Requisitos e instrucciones de ejecución

Se requiere el SDK de .NET 10. Desde la raíz del repositorio, ejecuta estos comandos para compilar el proyecto y correr la batería funcional.

```bash
dotnet build ./farmacia-angel.console/farmacia-angel.console.csproj
dotnet run --project ./farmacia-angel.console/farmacia-angel.console.csproj
```

## Pruebas funcionales

La batería comprueba las entidades, las reglas del catálogo, las operaciones de stock y la presentación del inventario. Las pruebas de caducidad usan fechas de referencia fijas. La consola muestra el resultado de cada caso y un resumen por módulo. Devuelve código `0` cuando todas las pruebas aprueban y `1` si alguna falla.

En la última verificación se ejecutaron **106 pruebas**, con **106 aprobadas y 0 fallidas**. La batería incluye las 82 pruebas del catálogo, entre ellas la regresión de **BUG-001**, y 24 del bloque de almacenes y lotes. La compilación terminó con **0 errores y 0 advertencias**.

## Limitaciones y deuda técnica conocida

- El catálogo vive en memoria y se pierde al terminar el proceso. La persistencia y la API están pendientes.
- La cantidad de stock se almacena temporalmente en `Producto`. Las existencias por almacén y lote y el historial de movimientos están pendientes. La disponibilidad de un lote combina su estado administrativo y su vigencia.
- Las consultas devuelven referencias mutables. Las llamadas directas a las entidades pueden eludir reglas que requieren consultar los catálogos, como la unicidad del SKU o del código de almacén y la compatibilidad de los controles del producto con sus lotes registrados.
- `Categoria` y `Laboratorio` registran modificaciones en operaciones equivalentes. `Producto` conserva la fecha cuando el estado no cambia.

## Metodología de desarrollo

El trabajo avanza en incrementos que pasan por análisis, diseño, descomposición en tareas, implementación, revisión, pruebas e integración. Cada incremento se valida contra sus reglas de negocio antes de incorporarse al proyecto.

La inteligencia artificial se utiliza para asistir en el análisis, la implementación y la revisión. Las decisiones de arquitectura, la definición de reglas de negocio y la aceptación de cambios permanecen bajo supervisión humana.
