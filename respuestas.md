# C3

1. Incidente 1

IP: 192.0.2.88
Agente: Go-http-client/2.0
Huella:b90c4e11a6d5
Inicio 09:14:52.016
Fin 09:15:56.883

Intento´ entrar varias veces con distintos correos.
Llego´ al limite de intntos (429).
Bloquearia temporalmente la IP.

2.Incidente 2

IP: 198.51.100.31
Agente: curl/8.5.0
Huella: e27d5c90f1a4
Inicio 10:05:58.730
Fin 10:06:19.047

Usuario 5 intento´ borrar prodctos y ver otros
usuarios sin permisos, por eso le salio´ 403.
Mantendri´a la restriccion por roles.

3. Error normal

10:20:44.902 cid b4c5d6e7
Intento´ crear una categoria con nombre repetido
y por eso devolvio´ 409. Es un error de datos.