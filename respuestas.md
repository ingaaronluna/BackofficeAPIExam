# Parte C3 - Analisis de incidentes

## Incidente 1

- IP: 192.0.2.88
- User-Agent: Go-http-client/2.0
- Huella: b90c4e11a6d5
- Inicio: 09:14:52.016
- Fin: 09:15:56.883

Se observan multiples intentos fallidos de login utilizando diferentes correos. Es compatible con un intento automatizado de obtener acceso a cuentas.

Las respuestas 401 indican credenciales invalidas. Las respuestas 429 indican que el limite de intentos funciono.

Medida: mantener el rate limiting y monitorear los intentos repetidos de inicio de sesion.

## Incidente 2

- IP: 198.51.100.31
- User-Agent: curl/8.5.0
- Huella: e27d5c90f1a4
- Inicio de accesos denegados: 10:05:58.730
- Fin: 10:06:19.047

El usuario 5 inicio sesion correctamente, pero intento desactivar los productos 1, 2 y 3 y acceder al listado de usuarios sin los permisos necesarios.

Las peticiones fueron rechazadas con HTTP 403.

Medida: mantener el control de acceso por roles y registrar los accesos denegados como Warning.

## Error que no constituye un ataque

El error ERR de las 10:20:44.902, con CID b4c5d6e7, corresponde a un intento de crear una categoria con nombre duplicado.

MySQL rechazo el registro por la restriccion de unicidad y la API respondio HTTP 409 Conflict.

No existe evidencia suficiente para clasificar este error como un ataque.


## Parte A3 - Verificacion de secretos

Se reviso el historial de Git buscando referencias a la contrasena de MySQL y la clave de cifrado. Las coincidencias del README corresponden a ejemplos de configuracion, no a credenciales reales.

Los secretos se configuraron localmente mediante User Secrets.
