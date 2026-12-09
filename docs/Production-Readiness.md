# Preparación para producción

| Control | Responsable propuesto | Implementación o trabajo pendiente |
| --- | --- | --- |
| OPS-ACCOUNT | Mantenimiento de CEMS | Cinco solicitudes por minuto por acción y dirección IP en Login y Register. El bloqueo por cuenta de Identity sigue deshabilitado. Validar el presupuesto con tráfico compartido y un proxy confiable. |
| OPS-HTTP-LOG | Operador del alojamiento | Método, ruta, estado y duración. Revisar evidencia de GET, 429 y 500, aprobar almacenamiento restringido y definir acceso, retención y rotación. |
| OPS-SQL | Operador de despliegue y DBA | Configurar `ConnectionStrings:DefaultConnection` mediante el almacén del host. Separar el principal de ejecución del principal de migración. Verificar sus permisos con datos de prueba. |
| OPS-SESSION | Operador del alojamiento | La cookie de producción exige HTTPS y usa HttpOnly y SameSite Lax. Pendientes la custodia persistente y el cifrado de las claves de Data Protection, acceso del proceso y prueba de reinicio. |
| OPS-NETWORK | Infraestructura | Pendientes el host, TLS, puertos y redes de proxies de confianza. No se procesan encabezados reenviados sin una configuración autorizada. |
| OPS-TIME | Responsable de política del curso | `ApplicationTimeZone` permite fijar la zona del campus. Pendientes la zona institucional, la política DST y la inspección de datos existentes. |
| OPS-DATA | Responsable de privacidad | Pendientes retención, acceso a copias y manejo de incidentes. Las operaciones privilegiadas se registran con identificadores y correlación, sin incluir un listado de participantes. |
| OPS-RECOVERY | DBA y responsable de copias | Pendientes objetivos de recuperación, custodia de copias cifradas y ensayo de restauración con datos desechables. |

## Autoridades

| Autoridad | Responsabilidad |
| --- | --- |
| Identidad SQL de ejecución | Lectura y escritura necesarias para las operaciones MVC, EF e Identity. |
| Identidad SQL de migración | Cambios de esquema aprobados durante el despliegue. |
| DBA | Administración de la instancia, aprovisionamiento, copias y restauración. |
| Responsable de identidad | Gobernanza de roles y revocación de accesos privilegiados. |
| Responsable de privacidad | Política de retención y tratamiento de datos de participantes y evidencias. |

## Datos y configuración

- Desarrollo usa User Secrets para la conexión y `SeedAccounts:*`. El host de producción administra su propia configuración y credenciales.
- Las cuentas almacenan nombre, correo, datos de Identity y roles. Los administradores autorizados gestionan la membresía de Organizer.
- Los eventos conservan su propietario y las inscripciones vigentes. El participante ve sus inscripciones. La lista con nombres y correos exige Organizer y propiedad del evento o la combinación de Organizer y Administrator.
- Copias, diagnósticos y capturas pueden contener identificadores. Definir su custodia y retención antes de publicar evidencias.

**Decisión actual:** preparación local. El host, los responsables operativos definitivos y las políticas de tiempo, datos y recuperación quedan pendientes antes de aprobar el despliegue.
