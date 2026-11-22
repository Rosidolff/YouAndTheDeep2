# You and the Deep

Juego submarino en 2.5D hecho en Unity 6 (6000.6.3f1, URP). Pilotas a **Deep**, un pequeño submarino, por cuevas oscuras buscando el origen de una luz extraña. La linterna es tu vida: sin batería solo verás los orbes luminosos que la recargan. Los torpedos y la batería que te queden al final de cada nivel son tu puntuación.

Proyecto final del curso de 2.5D, derivado de los proyectos del curso **RocketBoost3D** (jugabilidad) y **SnowSurfer** (menús y progresión).

## Controles

| Acción | Tecla |
|---|---|
| Moverse | WASD / flechas / stick izquierdo |
| Disparar un torpedo hacia el ratón | Clic izquierdo |
| Encender y apagar la linterna | Clic derecho |
| Luces alrededor del submarino en lugar de la linterna (gastan el doble) | F |
| Pausa | Esc |

## Funcionalidades

- Menú, selección de nivel (se desbloquean al jugar), selección de color del submarino, ajustes y créditos.
- Tres niveles hechos con Unity Terrain y un fondo con paralaje por perspectiva.
- Obstáculos que se mueven (roca roja que sube y baja, setas que se estiran, erizos, barras de roca giratorias) y rocas rompibles.
- Power ups: vida, torpedos y batería (la gasolina del juego).
- Mesa de volumen con Master, Música y Efectos, guardada entre partidas.
- Menú de pausa.
- Guarda la mejor puntuación de cada nivel y el nivel máximo alcanzado, y hay checkpoints dentro de cada nivel.
- Zonas de aparición de enemigos con cangrejos, caballitos de mar, peces globo, gambas, pulpos y sepias.
- Posprocesado (bloom, viñeta, color) e iluminación dinámica.
- Funcionalidades nuevas: una linterna con batería que hace falta para ver, y torpedos apuntados con el ratón que rompen rocas para abrir camino.

## Puntuación

Cada torpedo que conserves vale 20 puntos y cada segundo de batería que te quede vale 3 puntos.

## Estructura del proyecto

`Assets/Scripts` (todos los scripts del juego), `Prefabs`, `Scenes`, `PowerUps`, `Audio`, `Particles`, `Material`, `Models`, `Terrain`, `YouAndTheDeepAssets` (arte, música y sonido de terceros), `Docs/Desviaciones.md` (diferencias con los proyectos del curso).

## Enlaces

- itch.io: _pendiente_
- Vídeo de gameplay (Canva): _pendiente_

## Créditos

Diseño y desarrollo: Pepito. Ayuda con la programación: Claude (Anthropic). Basado en los proyectos del curso RocketBoost3D y SnowSurfer. Las criaturas, el decorado, la música y los efectos de sonido vienen de paquetes de assets de terceros (lista pendiente).
