# El misterio de Tiwanaku

> *El sol de Tiwanaku se está apagando. Recorre las terrazas del templo, recupera las 24 chakanas sagradas y abre la Puerta del Sol antes del ocaso.*

## Estado del proyecto

- **Fase 1 — Identidad visual y narrativa:** completada.
- **Fase 2 — Escenario 3D del altiplano:** implementada en el generador de escena.
- **Fase 5 — Acertijos y mecanismos:** implementada (primer acertijo funcional).

Ambas fases transforman el proyecto **sin crear un proyecto nuevo** y **sin sustituir las mecánicas que ya funcionaban** (movimiento, salto, cámara, vidas, respawn y puntuación).

- Nombre visible: **El misterio de Tiwanaku** (`PlayerSettings.productName`).
- Escena jugable: `Assets/Scenes/MainScene.unity`.
- Escena anterior conservada: `Assets/Scenes/Legacy/MainScene_CoinAdventure.unity`.
- Copia de seguridad completa: `D:\Proyecto Multimedia\Backups\CoinAdventure3D_20261116_194546`.

> **Nota de honestidad histórica:** el nivel es una obra de ficción *inspirada* en la arquitectura y el paisaje del altiplano andino. No reproduce con exactitud arqueológica Tiwanaku ni afirma hechos históricos; las formas, proporciones y símbolos son interpretaciones estilizadas.

## Controles

| Acción | Teclado | Mando |
|---|---|---|
| Mover | WASD / flechas | Stick izquierdo |
| Saltar | Espacio | Botón A / Cruz |
| Interactuar con el mecanismo | E | — |
| Girar piedra 1 / 2 / 3 (con el panel abierto) | 1 / 2 / 3 o clic en «Girar» | — |
| Cerrar el panel del acertijo | E o Esc | — |
| Reiniciar (Game Over o nivel completado) | R / Enter | Start / A |

## Narrativa

El jugador es un viajero que llega al altiplano cuando el sol comienza a apagarse. Debe cruzar las terrazas de Kalasasaya, el canal de agua, el templo semisubterráneo y la avenida procesional, recuperando las **chakanas** (cruces andinas doradas) y evitando a los **guardianes de piedra**.

Al llegar a la **Puerta del Sol**, el nivel termina y se muestra el resumen de chakanas recogidas.

## Recorrido del nivel

| Zona | Coordenadas Z | Contenido |
|---|---|---|
| Explanada de ichu | -6 .. 16 | Inicio, altares de piedra, 2 guardianes, caminos de lajas |
| Escalinata ceremonial | 16 .. 19 | 3 peldaños de arenisca |
| Terraza de Kalasasaya | 19 .. 30 | Complejo de ortostatos y dinteles, altar central, 2 guardianes, 2 trampas |
| Canal de agua | 30 .. 38 | Balsa de piedra móvil, totoras en las orillas |
| Terraza del templo | 38 .. 48 | Muros en ruinas con hornacinas, piedra solar, guardián, trampa |
| Piedras de paso | 48 .. 56 | 3 plataformas de andesita sobre una quebrada seca |
| Avenida procesional | 56 .. 72 | Estelas, muros laterales, altares, mecanismo de las tres piedras, 4 chakanas, 2 guardianes con espinas |
| Puerta del mecanismo | 71.9 | Puerta de piedra cerrada hasta resolver el acertijo |
| Plaza de la Puerta del Sol | 72 .. 88 | Puerta del Sol (meta), muros perimetrales, 4 estelas, 2 braseros, piedra de ofrenda |

## Fase 2 — Escenario del altiplano

### Terreno y horizonte

- **Llanura del altiplano**: plano decorativo de 340 × 380 m situado en `y = -1.55`, **sin collider**. Los cuerpos de las terrazas caminables se hunden hasta apoyarse en ella, de modo que no hay caras flotantes.
- **Manchas de ichu**: 40 discos de vegetación dispersos por la llanura, fuera del corredor jugable.
- **Quebrada seca** bajo las piedras de paso (solo visual).
- **Cordillera low-poly**: 16 montañas facetadas con cumbres nevadas repartidas en un anillo de 150–240 m de radio, más 8 serranías medias de transición.
- **Nubes facetadas**: 7 mallas de nube de altura sobre el nivel.

### Arquitectura

- **Complejo tipo Kalasasaya** (z 19–30): 10 ortostatos con capitel, 8 dinteles, muros en ruinas a ambos lados y altar central con bloques caídos. El corredor central queda despejado para no bloquear la ruta.
- **Templo semisubterráneo** (z 38–48): muros en ruinas con hornacinas talladas, escalones de acceso y piedra solar con disco dorado.
- **Avenida procesional** (z 56–72): 8 estelas con relieve solar, muros laterales y 2 altares.
- **Plaza de la Puerta del Sol** (z 72–88): muros perimetrales, 4 estelas, 2 braseros con luz cálida y piedra de ofrenda.
- **Monolitos**: 6 monolitos inclinados con rostro tallado (ojos, nariz, boca), chakana en el pecho y musgo.
- **Chullpas**: 4 torres de inspiración andina con bandas de piedra y puerta ritual.
- **Caminos de piedra**: tramos de lajas procedurales en cada zona caminable (explanada, Kalasasaya, templo, avenida y plaza).

### Vegetación y rocas

- **Ichu**: 48 matas dentro del nivel + 40 en la llanura, con malla de hojas triangulares de doble cara.
- **Totoras**: 16 matas de junco en las orillas del canal.
- **Rocas**: 30 rocas facetadas junto al recorrido + 22 rocas grandes en la llanura.

### Iluminación y atmósfera

- **Sol cálido** direccional a 38° de inclinación, sombras suaves, con `shadowBias = 0.12` y `shadowNormalBias = 1.0` para evitar el *shadow acne* en superficies grandes y planas.
- **Luz de relleno fría** direccional sin sombras, para suavizar las caras en penumbra.
- **Ambiente triple (Trilight)**: cielo azul frío, ecuador cálido y suelo terroso.
- **Niebla exponencial cuadrática** (`density = 0.0032`) para dar profundidad a la cordillera.
- **Cielo procedural** `M_Cielo_Altiplano` (degradado azul, horizonte cálido y disco solar).
- **Post-procesado** en `Assets/Settings/Tiwanaku_VolumeProfile.asset`: tonemapping ACES, contraste, bloom suave y viñeta. Es un perfil propio del nivel; no modifica el perfil por defecto del proyecto.

### Optimización

- Mallas low-poly reutilizables creadas como assets en `Assets/Art/Tiwanaku/Meshes/` (`SM_Montana_A/B`, `SM_Roca_A/B`, `SM_Nube`, `SM_Ichu`, `SM_Totora`).
- Objetos decorativos marcados con `BatchingStatic` / `OccludeeStatic` para que Unity agrupe draw calls.
- Rocas, vegetación, montañas, nubes y caminos **no proyectan sombras** (solo las reciben), reduciendo el coste del shadow map.
- La llanura y los caminos no tienen collider: no añaden coste de física ni alteran caídas, saltos o respawn.

## Fase 5 — Acertijos y mecanismos

### Acertijo 1: el mecanismo de las tres piedras

Se encuentra en la avenida procesional (x ≈ -4.2, z ≈ 63.4), frente a la puerta de piedra que cierra el paso a la plaza de la Puerta del Sol.

1. El jugador se acerca al mecanismo y aparece el aviso **«Pulsa E para examinar el mecanismo»**.
2. Al pulsar **E** se abre un panel con tres sellos.
3. Las teclas **1**, **2** y **3** (o los botones «Girar») cambian la orientación de cada piedra.
4. La inscripción del panel da la pista: *«Primero el Sol, luego la Montaña, al final el Agua.»*
5. La combinación correcta es **Sol · Montaña · Agua** (piedra 1 = Sol, piedra 2 = Montaña, piedra 3 = Agua).
6. Al alinearla se muestra el banner **«¡ACERTIJO RESUELTO!»**, las piedras se doran, se encienden luces y la puerta de piedra desciende.
7. La puerta desactiva su colisión al terminar la animación y deja libre el acceso a la plaza.

El panel puede cerrarse con **E** o **Esc**, y se cierra solo si el jugador se aleja. Los controles de movimiento, salto, cámara y puntuación no cambian: el panel no bloquea el juego.

> **Nota:** el mecanismo es una invención lúdica inspirada en patrones geométricos andinos. No representa un ritual ni un dispositivo histórico real.

### Arquitectura reutilizable

| Script | Responsabilidad |
|---|---|
| `Assets/Scripts/Puzzles/PuzzleManager.cs` | Proximidad, tecla E, panel, combinación, resolución y efectos |
| `Assets/Scripts/Puzzles/PuzzleBlock.cs` | Piedra giratoria con 4 estados y animación suave |
| `Assets/Scripts/Puzzles/PuzzleGate.cs` | Puerta de piedra: descenso animado, retumbo procedural, runas y colisión |

Para crear otro acertijo:

1. Colocar varios objetos con `PuzzleBlock` (cada uno con su pieza giratoria `Giro`).
2. Añadir un objeto con `PuzzleManager` y asignarle `blocks`, `solution` y la `gate`.
3. Asignar la interfaz (aviso, panel, textos y botones). El generador de escena ya crea una para el primer acertijo y puede reutilizarse como plantilla.

La comprobación de la combinación es genérica: `PuzzleManager` compara el `State` de cada piedra con `solution`; el número de piedras y de símbolos puede variar.

### Efectos visuales

- Las piedras cambian de material a un oro emisivo (`M_Sello_Resuelto`) con un pulso de escala.
- Destello de luz cálida en el mecanismo y luces de celebración que suben de intensidad.
- La puerta desciende con vibración y enciende sus runas (`M_Brasa`).
- Retumbo grave generado por código (`AudioClip` procedural), sin archivos de audio externos.
- Banner de éxito con fundido de entrada y salida.

## Paleta y materiales

Los materiales nuevos están en `Assets/Materials/Tiwanaku/` y los antiguos se conservan en `Assets/Materials/`.

### Fase 1

| Material | Uso |
|---|---|
| `M_Andesita` | Cuerpos de terreno, pilares, guardianes |
| `M_Arenisca` | Losas de terrazas, capiteles, dinteles |
| `M_Oro` | Chakanas, discos solares, detalles |
| `M_Turquesa` | Ojos de guardianes, relieves, poncho |
| `M_Terracota` | Estelas laterales, obstáculos |
| `M_Ichu` | Superficie de paja brava |
| `M_Nieve` | Cumbres de montañas |
| `M_Sol` | Disco solar de la Puerta del Sol |
| `M_Peligro` | Trampas y guardianes con espinas |
| `M_Player_Tiwanaku` | Jugador provisional (poncho andino) |

### Fase 2

| Material | Uso |
|---|---|
| `M_Andesita_Clara` | Piedra envejecida clara, rocas, muros |
| `M_Andesita_Oscura` | Piedra oscura, rocas lejanas, contrastes |
| `M_Arenisca_Clara` | Lajas de camino, capiteles, escalones |
| `M_Tierra` | Llanura del altiplano y serranías |
| `M_Junco` | Totoras del canal |
| `M_Musgo` | Desgaste vegetal en muros y monolitos |
| `M_Roca_Lejana` | Cordillera de fondo |
| `M_Brasa` | Brasas emisivas de los braseros |
| `M_Sello_Resuelto` | Oro emisivo de las piedras al resolver el acertijo |
| `M_Cielo_Altiplano` | Skybox procedural del nivel |

## Scripts reutilizados

| Sistema | Script | Cambios |
|---|---|---|
| Movimiento, salto, gravedad, mando | `PlayerMovement.cs` | Ninguno |
| Cámara en tercera persona | `CameraFollow.cs` | Ninguno |
| Vidas, daño, respawn | `PlayerHealth.cs` | Ninguno |
| Puntuación y estado de partida | `GameManager.cs` | Solo textos visibles («Chakanas») |
| Recolección | `Coin.cs` | Ninguno; se usa para las chakanas |
| Guardianes | `Enemy.cs` | Ninguno; solo cambia el aspecto |
| Trampas | `Obstacle.cs` | Ninguno; solo cambia el material |
| Meta | `Goal.cs` | Ninguno; ahora vive en la Puerta del Sol |
| Puntos de control | `Checkpoint.cs` | Ninguno; solo cambia el aspecto |
| Balsa móvil | `MovingPlatform.cs` | Ninguno; solo cambia el material |

## Generador de escena

Toda la escena se reconstruye desde `Assets/Editor/InitialSceneSetup.cs`.

### Desde el editor (recomendado)

1. Abrir Unity con el proyecto.
2. Menú **El misterio de Tiwanaku → Reconstruir Escena Completa (MainScene)**.
3. Confirmar. La escena se regenera y se guarda.
4. Pulsar **Play**.

La primera reconstrucción crea automáticamente:

- `Assets/Materials/Tiwanaku/M_Cielo_Altiplano.mat`
- `Assets/Settings/Tiwanaku_VolumeProfile.asset`
- `Assets/Art/Tiwanaku/Meshes/*.asset`

### Por línea de comandos (Unity cerrado)

```powershell
& "E:\Unity\Editor\Unity.exe" -batchmode -projectPath "D:\Proyecto Multimedia\CoinAdventure3D" `
  -executeMethod CoinAdventure3D.Editor.InitialSceneSetup.RebuildSceneBatch -quit `
  -logFile "E:\UnityTemp\opencode\rebuild_tiwanaku.log"
```

## Acciones manuales

- **Regenerar la escena**: el generador sobrescribe `MainScene.unity`; la versión anterior está en `Legacy` y en la copia de seguridad.
- **Nombre del juego**: se aplica desde `PlayerSettings` al regenerar. Si se cambia manualmente en Project Settings, Unity puede conservarlo, pero el generador lo restablece en la siguiente reconstrucción.
- **Materiales y mallas**: el generador crea los assets que falten y reutiliza los existentes. Si quieres forzar la regeneración de una malla o un material, borra su archivo `.asset`/`.mat` y vuelve a reconstruir la escena.
- **Perfil de post-procesado**: puedes editar `Tiwanaku_VolumeProfile.asset` en el inspector sin tocar el código; el generador solo lo crea si no existe.
- **Modelos, texturas y audio**: esta fase sigue usando primitivas, mallas procedurales y materiales URP Lit. Los recursos externos (esculturas detalladas, texturas PBR, música andina) se incorporarán en fases posteriores.

## Próximas fases sugeridas

1. Sustituir primitivas por modelos 3D detallados de monolitos, chullpas y la Puerta del Sol.
2. Añadir texturas PBR de andesita, arenisca e ichu.
3. Incorporar audio: viento de altiplano, pasos, recogida de chakanas y música ceremonial.
4. Añadir un jefe final (guardián del sol) tras la Puerta del Sol.
5. Pantalla de título y menú de inicio con la narrativa.
6. Ampliar los acertijos con otros mecanismos (placas, contrapesos, secuencias de antorchas) reutilizando `PuzzleManager`.
