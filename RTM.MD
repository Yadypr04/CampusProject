# SRS Requirement Traceability Matrix

| Requirement | Implementation | Verification evidence | Status |
| --- | --- | --- | --- |
| SRS §3.1–3.2 | MVC solution, Razor views, project-owned CSS, xUnit project, Git | MVC project built on .NET SDK 10.0.404 with 0 warnings and 0 errors. VS Code terminal: solution build succeeded and xUnit passed (1 passed, 0 failed). | Partial |
| SRS §9.2 | `GET /Events` → `EventsController.Index` → Razor → HTML | Browser screenshot shows the expected title, shared navigation, and styling. The terminal shows the Events controller handling the request. Network status and Content-Type remain to be checked. | Partially verified |

## Lesson 01 manual checks

Record actual results for Home, Events, Privacy, shared navigation, CSS, keyboard focus, narrow layout, the controlled 404 for `/Events/NoSuchAction`, and the controller log.

## Lesson 02 — Relational data and public catalog

| Requirement | Implementation | Verification evidence | Status |
| --- | --- | --- | --- |
| UC-001 / FR-SRH-001 / BR-EVT-005 | EF Core query lists upcoming published events in chronological order. | SQL Server regression passed; browser list check pending. | Partially verified |
| UC-001 public event details | Details view loads the category and organizer. Missing and non-published events return HTTP 404. | SQL Server regression for draft and missing IDs passed; browser showed Library Research Night with Published status, Academic category, Campus Events Office organizer, and capacity of 60. | Verified |
| SRS relational persistence | SQL Server context maps events, categories, and organizers. | LocalDB running confirmed. InitialCemsCatalog generated and inspected: three tables, two foreign keys, and checks for capacity and event dates. xUnit applied the migration to isolated LocalDB databases; 2 passed, 0 failed. Development browser rendered the persisted Library Research Night detail. | Partial |

## Lección 03 — Búsqueda, filtrado y paginación

| Requisito | Implementación | Evidencia pendiente |
| --- | --- | --- |
| UC-001 / FR-SRH | El catálogo busca por título o ubicación, filtra por categoría y conserva los criterios al navegar. | Las pruebas de consulta pasaron. Falta la comprobación visual del formulario. |
| Paginación pública | Acepta tamaños 10, 25 y 50, ajusta páginas fuera de rango y devuelve HTTP 400 para un tamaño inválido. | dotnet test: 17 aprobadas, 0 fallidas en LocalDB, incluidos los casos HTTP. Falta la confirmación visual de navegación. |

## Lección 04 — Identidad y acceso protegido

| Requisito | Implementación | Evidencia |
| --- | --- | --- |
| UC-002 / FR-ACC | Registro, inicio y cierre de sesión con ASP.NET Core Identity y acceso protegido a Participant. | Migración AddIdentityAuthentication aplicada. Suite acumulada en LocalDB: 25 aprobadas, 0 fallidas. Falta comprobar el flujo visual en desarrollo. |
| Roles de Organizer y Administrator | Roles de Identity y cuentas locales configuradas mediante User Secrets. | Las pruebas HTTP verificaron el acceso según el rol de Organizer. El usuario confirmó que el inicio de sesión funcionó con las cuentas locales de Organizer y Administrator. |

## Lección 05 — Formularios y propiedad de eventos

| Requisito | Implementación | Evidencia pendiente |
| --- | --- | --- |
| UC-005 / FR-EVT | Organizer ve sus propios eventos y puede crear y editar borradores propios. | Comprobar el listado, la creación y la edición en el navegador. |
| Validación y propiedad | El servidor valida los campos, la categoría, el rol, el propietario y el estado antes de guardar. Los formularios POST requieren un token antifalsificación. | Suite acumulada en LocalDB: 36 aprobadas, 0 fallidas. |

## Lección 06 — Ciclo de vida de eventos

| Requisito | Implementación | Evidencia |
| --- | --- | --- |
| UC-005 / BR-EVT | El propietario puede publicar un borrador futuro, cancelar un evento publicado antes de su inicio, editar un evento publicado o en borrador y eliminar un borrador mediante confirmación. | Suite acumulada en LocalDB: 56 aprobadas, 0 fallidas, 0 omitidas. Prueba manual confirmada: publicación, edición, cancelación y eliminación de un borrador. |
| UC-001 / catálogo público | El catálogo excluye eventos cancelados y la URL de detalle existente muestra el aviso de cancelación. | La prueba HTTP pasó en LocalDB y se confirmó el flujo en el navegador. |

## Lección 07 — Inscripciones y capacidad

| Requisito | Implementación | Evidencia |
| --- | --- | --- |
| UC-003 / UC-004 | Inscripción con Identity, lista personal y cancelación de inscripciones propias antes del inicio. | Migración AddParticipantRegistrations generada y revisada. Las pruebas aplicaron la migración a bases aisladas de LocalDB. Prueba manual confirmada: la inscripción ocupa un cupo y la cancelación lo libera. |
| Capacidad e integridad | Índice único usuario-evento y transacciones en SQL Server para coordinar el último cupo con la edición de capacidad. | Suite acumulada en LocalDB: 70 aprobadas, 0 fallidas, 0 omitidas. Incluye pruebas de duplicados y competencia por el último cupo. |

## Lección 08 — Supervisión de inscripciones y administración

| Requisito | Implementación | Evidencia |
| --- | --- | --- |
| UC-006 | Organizer ve participantes y cupos de eventos propios. La lectura entre propietarios requiere también el rol Administrator. | Suite acumulada: 85 aprobadas, 0 fallidas, 0 omitidas. Comprobación manual confirmada: Organizer vio a Alex Morgan en la lista del evento. |
| UC-007 | Administrator concede o retira Organizer y administra categorías. El índice único impide nombres duplicados y se protege la eliminación de categorías en uso. | Migración EnforceCategoryNameUniqueness generada y revisada. La suite aplicó la migración en las bases de prueba de LocalDB. Verificación manual confirmada: conceder y retirar el rol Organizer y crear, editar y eliminar una categoría de prueba. |
| UC-008 | Administrator consulta todos los eventos con paginación y cancela eventos publicados que todavía no empiezan. | Suite acumulada: 85 aprobadas, 0 fallidas, 0 omitidas. Verificación manual confirmada: supervisión y cancelación de un evento publicado de otro organizador. |

## Criterios finales de aceptación

| Criterio | Evidencia observada | Estado |
| --- | --- | --- |
| AC-001 · Catálogo público | Pruebas de búsqueda, filtros, páginas y detalles en LocalDB. | Verificado en el entorno de prueba de las lecciones. |
| AC-002 · Cuentas y acceso | Pruebas HTTP de Identity y comprobación local de inicio de sesión. | Verificado en local para el flujo base. |
| AC-003 · Gestión de eventos | Pruebas de propiedad, formularios y ciclo de vida. Flujo confirmado en navegador. | Verificado en local para el flujo base. |
| AC-004 · Inscripciones | Pruebas HTTP y comprobación del cupo antes y después de cancelar. | Verificado en local para el flujo base. |
| AC-005 · Integridad | Pruebas de duplicados, último cupo, cambios de capacidad y restricciones de categorías. | Suite Release de lección 09 aprobada, incluidos los órdenes de bloqueo controlados. |
| AC-006 · Supervisión Organizer | Visualización de inscritos confirmada. Pruebas de alcance por propietario y roles. | Verificado en local para el flujo base. |
| AC-007 · Administración | Roles, categorías y cancelación confirmados. Pruebas de alcance y paginación. | Verificado en local para el flujo base. |
| AC-008 · Persistencia | Migraciones y lectura de datos guardados en LocalDB. | Pendientes reinicio y persistencia del despliegue. |
| AC-009 · Respuestas controladas | Validación, acceso y cupos probados. | Prueba HTTP de 429, 500 y exclusión de datos sensibles aprobada en LocalDB. |
| AC-010 · Regresión | Lección 08: 85 aprobadas, 0 fallidas. | Lección 09 en Release: 99 aprobadas, 0 fallidas, 0 omitidas. |
| AC-011 · Calidad | CSS semántico y controles de seguridad implementados. | Pendientes pruebas finales de accesibilidad, navegadores y rendimiento. |
| AC-012 · Despliegue | CI reutilizable y preparación descrita en docs/Production-Readiness.md. | Pendientes ejecución remota, host, URL y verificación del despliegue. |
| AC-013 · Reproducibilidad | README con entorno, configuración, migraciones, ejecución y pruebas. | Pendiente repetir desde un clon limpio y añadir la URL final. |

### Evidencia local de la lección 09

- .NET SDK 10.0.404, Release: compilación exitosa con 0 errores y 0 advertencias.
- Reloj configurable: 3 casos aprobados en el límite exacto de inicio.
- Prueba HTTP de metadatos y límite: el intento no alcanzó las aserciones porque esta sesión no pudo abrir la instancia LocalDB. El usuario ejecutó la suite en VS Code con acceso a LocalDB: 99 aprobadas, 0 fallidas y 0 omitidas (382.3 s). CI remoto pendiente.
- Ensayo de empaquetado y SHA-256 local en docs/Operations-SOP.md.
- Prueba manual de la lección 09 confirmada en el navegador: página de error genérica, límite de intentos de Login y flujo de inscripción y cancelación con cambios de cupo. Las mediciones de accesibilidad, compatibilidad y rendimiento siguen pendientes.
- CI remoto comprobado: CEMS CI #1 publicó el ZIP de la revisión 42444d3. Enlace y SHA-256 registrados en docs/Operations-SOP.md.
