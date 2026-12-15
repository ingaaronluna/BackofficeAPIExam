1. Hay dos incidentes de seguridad en el archivo. Para cada uno indica: qué cliente lo hizo (IP,
agente de usuario y huella), qué hizo, a qué hora empezó y terminó, y qué medida propones.


2026-12-09 09:14:55.388 INF cid=7e8f9a0b ip=192.0.2.88 ua=[Go-http-client/2.0] huella=b90c4e11a6d5 POST /api/auth/login respondió 429 en 0 ms (usuario anonimo)
2026-12-09 09:14:56.047 INF cid=1c2d3e4f ip=192.0.2.88 ua=[Go-http-client/2.0] huella=b90c4e11a6d5 POST /api/auth/login respondió 429 en 0 ms (usuario anonimo)

Lo hizo el mismmo cliente, que es un usuario anonimo con la huella b90c4e11a6d5, que empezo a   09:14:55.388 y acabo a 09:14:56.047 
hizo muchos requests superando el limite permitido en cierto tiempo, propongo la medida de suspender al usuario por más tiempo cada que supere el limite de intentos



2. Hay una línea de error (ERR) que no es un ataque. Indica cuál es y por qué lo sabes.

2026-12-09 10:20:44.902 ERR cid=b4c5d6e7 ip=203.0.113.10 ua=[Mozilla/5.0] huella=5d1e0a77c3b2 Excepción no controlada en POST /api/categorias

No es un ataque porque se quiere crear una categoria y puede ser que porque es de Mozilla el cors no lo permite.