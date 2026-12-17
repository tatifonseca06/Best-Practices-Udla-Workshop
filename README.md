# Best Practices – Taller de patrones de diseño (UDLA)

Solución del taller formativo sobre buenas prácticas, principios SOLID y patrones de diseño
aplicados al aplicativo de automóviles de *Codificando Con Patrones Cía. Ltda.*

📄 **Documento técnico:** [`docs/Documento_Tecnico_Patrones.docx`](docs/Documento_Tecnico_Patrones.docx)
(problemas encontrados, restricciones, patrones seleccionados con su UML y justificación).

## Requerimientos y solución

| Requerimiento | Patrón / técnica aplicada | Archivos principales |
|---|---|---|
| R1 – Add Mustang / Add Explorer (el repositorio “no funcionaba”) | **Repository** con CRUD completo + Inyección de dependencias. El `Index` ya no lee el Singleton directamente. Acciones con POST + token CSRF. | `Controllers/HomeController.cs`, `Repositories/*` |
| R2 – Probar sin base de datos | Repositorio **en memoria** seleccionable por configuración (`Persistence:Provider`) | `appsettings.json`, `Infraestructure/DependencyInjection/ServicesConfiguration.cs` |
| R3 – Año actual + 20 propiedades por defecto | **Builder** + `VehicleDefaults` (única fuente de valores por defecto) | `ModelBuilders/CarBuilder.cs`, `ModelBuilders/VehicleDefaults.cs` |
| R4 – Nuevo modelo Ford Escape (Red) | **Factory Method** registrado en el contenedor DI (cumple OCP) | `Infraestructure/Factories/*` |
| Transversal | **Singleton** corregido (thread-safe con `Lazy<T>`, constructor privado) | `Infraestructure/Singletons/VehicleCollection.cs` |

## Diagramas UML

### Repository + Inyección de dependencias
![Repository](docs/uml/1_repository.png)

### Builder + VehicleDefaults
![Builder](docs/uml/2_builder.png)

### Factory Method
![Factory Method](docs/uml/3_factory.png)

### Singleton
![Singleton](docs/uml/4_singleton.png)

### Secuencia: alta de un Ford Escape
![Secuencia](docs/uml/5_secuencia.png)

Las fuentes Mermaid de los diagramas están en `docs/uml/*.mmd`.

## Cómo ejecutar

Requiere el [SDK de .NET 8](https://dotnet.microsoft.com/download/dotnet/8.0).

```bash
dotnet test "Best Practices.sln"        # 20 pruebas unitarias (xUnit)
dotnet run --project BestPractices      # levanta la aplicación web
```

## Cómo extender

- **Nuevo modelo:** crear una clase que herede de `Creator` y registrarla con una línea en `ServicesConfiguration`. El controlador y la vista no cambian.
- **Nueva propiedad por defecto:** agregar la propiedad en `Vehicle`, su valor en `VehicleDefaults` y asignarla en `CarBuilder.Build()`.
- **Conectar la base de datos:** implementar `DBVehicleRepository` y poner `"Provider": "Database"` en `appsettings.json`.
