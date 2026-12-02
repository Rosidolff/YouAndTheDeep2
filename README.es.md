<div align="center">

# You and the Deep

![You and the Deep](Media/title.jpg)

*En lo más profundo, solo tu propia luz te guarda de la oscuridad...*

Juego submarino en 2.5D hecho en Unity 6 por **Juan Martinez (Rosidolff)**.

**[Juégalo en itch.io](https://rosidolff.itch.io/you-and-the-deep)** · [English](README.md) · Español

</div>

---

## Índice

- [Historia](#historia)
- [Cómo se juega](#cómo-se-juega)
- [Controles](#controles)
- [Niveles](#niveles)
- [Funcionalidades](#funcionalidades)
- [Las mecánicas en acción](#las-mecánicas-en-acción)
- [Detalles técnicos](#detalles-técnicos)
- [Créditos](#créditos)

## Historia

Deep, un pequeño submarino de exploración, pierde el contacto con la superficie en mitad de una inmersión. La radio calla y arriba queda demasiado lejos: solo quedáis tú y el abismo. Allí abajo no llega el sol. Solo ves lo que alumbra tu foco, y el foco se come la batería.

En el fondo, una luz extraña se filtra por grietas en la roca. Cada grieta te lleva más hondo, más cerca del lugar de donde sale esa luz. Cada batería que encuentras es más tiempo de luz y cada torpedo es una roca menos entre tú y la siguiente grieta. Lo que conserves al final es tu puntuación.

## Cómo se juega

Llega a la grieta de luz del final de cada nivel sin quedarte sin batería.

- **La luz es tu combustible.** El foco gasta batería. Sin ella casi no ves nada, solo los orbes brillantes que te dan baterías nuevas.
- **Los torpedos abren camino.** Rompen rocas y acaban con los enemigos.
- **Ahorra recursos.** Cada torpedo que guardes vale 20 puntos y cada segundo de batería que te quede vale 3.
- **Morir se paga.** Vuelves al último checkpoint solo con la batería y los torpedos de base. Todo lo que habías reunido se queda en el fondo.

![Partida](Media/movimiento.gif)

## Controles

| Acción | Tecla |
|---|---|
| Moverse | WASD / flechas |
| Disparar un torpedo hacia el ratón | Clic izquierdo |
| Encender / apagar el foco | Clic derecho |
| Luces en corona alrededor del casco (doble de batería) | F |
| Pausa | Esc |

## Niveles

| # | Nivel | Descripción |
|:-:|---|---|
| 1 | **Tutorial** | Aprende a moverte, alumbrar y disparar. |
| 2 | **Ruins** | Un templo hundido lleno de rocas que romper. |
| 3 | **The Caves** | Túneles oscuros y huesos antiguos. El más difícil. |

![Niveles](Media/levels.jpg)

## Funcionalidades

**Mecánicas nuevas**
- Un foco con batería que hace falta para ver.
- Torpedos apuntados con el ratón que rompen rocas y acaban con los enemigos.

**Jugabilidad**
- Obstáculos que se mueven: rocas rojas que suben y bajan, setas que se estiran y erizos que se inflan.
- Rocas rompibles que cierran el paso.
- Power ups: vida, torpedos y baterías (la gasolina del juego).
- Enemigos: cangrejos, caballitos de mar, peces globo, gambas, pulpos y sepias, con zonas de aparición.
- Checkpoints. Se guardan la mejor puntuación de cada nivel y el nivel más alto alcanzado.

**Menús y presentación**
- Menú principal, selección de nivel (se desbloquean al jugar), selección de color del submarino, ajustes y créditos.
- Menú de pausa con mesa de volumen (Master, Música y Efectos) que se guarda entre partidas.
- Posprocesado (bloom, viñeta, corrección de color) e iluminación dinámica.
- Inglés y castellano, se cambia desde los ajustes.

## Las mecánicas en acción

| Foco (clic derecho) | Luces en corona (F, doble de batería) |
|:-:|:-:|
| ![Foco](Media/luz_frontal.gif) | ![Luces en corona](Media/luz_anillo.gif) |
| **Torpedos apuntados con el ratón** | **Power ups: baterías y torpedos** |
| ![Torpedos](Media/torpedo.gif) | ![Power ups](Media/recargas.gif) |
| **El arrecife** | **Las ruinas** |
| ![Arrecife](Media/dron_arrecife.gif) | ![Ruinas](Media/dron_ruinas.gif) |

![Enemigos](Media/enemies.jpg)

## Detalles técnicos

| | |
|---|---|
| Motor | Unity 6 (6000.6.3f1) |
| Render pipeline | Universal Render Pipeline (URP) |
| Plataformas | Windows y WebGL (navegador) |
| Idiomas | Inglés, castellano |

## Créditos

| Rol | Crédito |
|---|---|
| Diseño y desarrollo | **Juan Martinez (Rosidolff)** |
| Modelo del submarino | Juan Martinez (Rosidolff) |
| Basado en | El proyecto *RocketBoost3D* de Sergio Banderas |
| Música | *Underwater* de Cleyton Kauffman, *Aquaria* de cynicmusic, *Nautilus* de poinl (CC0) |
| Efectos de sonido | OpenGameArt (CC0) |
| Criaturas y escenario | Packs gratuitos de la Unity Asset Store |
| Texturas | Poly Haven y OpenGameArt (CC0) |
| Herramientas | Unity 6, DOTween de Demigiant |

La lista completa con todos los autores y licencias está en [Assets/Docs/Credits.md](Assets/Docs/Credits.md).
