# Procedimiento de publicación y recuperación

1. Identificar el commit aprobado. Confirmar que CI compiló en Release y que la suite SQL Server pasó. Guardar el enlace de la ejecución, el resumen de pruebas y el SHA-256 que publica el workflow.
2. Verificar el host autorizado, la configuración protegida, la identidad de ejecución SQL, la identidad de migración, TLS y las claves de sesión persistentes.
3. Revisar el historial de migraciones y comprobar el destino. Confirmar una copia recuperable y un procedimiento de reversión. El operador de despliegue aplica las migraciones revisadas.
4. Promover el paquete verificado y probar catálogo, acceso por rol, inscripción, cupo y persistencia después de reiniciar. Registrar URL, revisión, fecha y resultado.
5. Si la versión falla, detener la promoción, recopilar los identificadores de correlación y consultar los diagnósticos restringidos. Volver a la versión anterior después de verificar su compatibilidad con el esquema. El DBA dirige cualquier restauración a partir de una copia aprobada.

## Respuesta a incidentes

- Fallo de aplicación o SQL: identificar la revisión, la hora y el identificador de correlación. El operador comprueba conectividad y estado del servicio. El DBA decide si corresponde restaurar.
- Cuenta privilegiada comprometida: el responsable de identidad revoca el acceso y las sesiones pertinentes. Operaciones preserva la evidencia restringida y revisa cambios de roles y cancelaciones.
- Exposición de inscripciones: limitar el acceso a la evidencia y escalar al responsable de privacidad. Registrar el alcance observado sin copiar el listado de participantes.

**Evidencia pendiente:** ejecución remota de CI, SHA-256 de la versión probada, migración del host, prueba de reinicio, ensayo de recuperación y aprobación del operador.

## Ensayo de empaquetado local

Se compiló y empaquetó el árbol de trabajo de la lección 09 con .NET SDK 10.0.404 en configuración Release. SHA-256 del TAR local: `7DF5AFB2A70FC190AFCD6A6B7C6ED2D22B2EF7D9CAFC70D347BB7139C4E1C938`. Este ensayo precede al commit y a la ejecución completa de CI.

## GitHub Actions — primera ejecución aprobada

- [CEMS CI #1](https://github.com/Yadypr04/CampusProject/actions/runs/48420452172), revisión 42444d3.
- Compilación Release, pruebas de SQL Server y publicación del ZIP completadas.
- SHA-256 del ZIP: 63EF9BB11E294C32F92DEAFFDFD627C105E4106CE21818A8B6774739FE4D97C0.
