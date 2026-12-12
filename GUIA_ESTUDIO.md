# Guía de estudio del MVP 0.3

Abre `Assets/Scenes/SampleScene.unity` en Unity 6000.3.21f1 y entra en Play Mode. El objetivo sigue siendo llegar al refugio. Hay tres Grunts en el camino y John empieza con tres puntos de vida.

| Acción | Control |
| --- | --- |
| Moverse | A/D o flechas izquierda/derecha |
| Saltar desde el suelo | Espacio |
| Disparar en la dirección que mira John | F. Mantener la tecla repite el disparo |
| Volver al inicio | R |

## Cómo se conectan los scripts

| Script | Componentes y responsabilidad |
| --- | --- |
| `JohnMovement` | Lee el teclado en `Update`. Aplica la velocidad al `Rigidbody2D` en `FixedUpdate` y detecta la capa `Ground` con `OverlapCircle` en `GroundCheck`. También orienta el `SpriteRenderer`, reproduce salto y aterrizaje y expone el estado que usa la animación. |
| `JohnShooting` | Instancia el Prefab `Bullet` en `FirePoint`, que se refleja según la dirección del `SpriteRenderer`. Gestiona la cadencia, reproduce el disparo y avisa a `JohnAnimation` cuando sale una bala. |
| `Bullet` | Mueve un `Rigidbody2D` sin gravedad. Su `BoxCollider2D` está marcado como `Is Trigger`. Al tocar `Ground` o herir a un Grunt, registra un solo impacto, genera `BulletImpact` y se destruye. Las balas que siguen en vuelo caducan a los tres segundos. |
| `EnemyPatrol2D` | Mueve el `Rigidbody2D` cinemático del Grunt con `MovePosition`. Comprueba el suelo por delante del borde de su propio collider y busca paredes con rayos en la capa `Ground`. Gira al detectar un borde, una pared o su límite de patrulla. Cada impacto válido le quita un punto. A cero desactiva el collider, reproduce su muerte y se elimina. |
| `PlayerHealth` | Lee el contacto con el collider de un Grunt mediante `OnTriggerEnter2D` y `OnTriggerStay2D`. Quita un punto, actualiza tres `Image` del `Canvas` y aplica un segundo de invulnerabilidad compartido entre todos los enemigos. Usa la transparencia del sprite para mostrar ese período. Un enemigo que ya agotó su vida deja de causar daño. |
| `JohnAnimation` | Selecciona el estado del `Animator` existente en `LateUpdate` según la derrota, el suelo, el movimiento y el disparo. Los clips cambian el sprite por fotogramas. Durante el salto, John mantiene la animación aérea y puede disparar. |
| `LevelFlow2D` | Usa el trigger del refugio para mostrar la victoria. Muestra la derrota al llegar a cero puntos y detiene movimiento, disparo y recepción de daño cuando termina la partida. Recarga `SampleScene` con R o al caer bajo el nivel durante la partida. La recarga repone la vida y reconstruye las instancias del nivel. |
| `CameraFollow2D` y `ParallaxBackground2D` | La cámara ortográfica sigue a John horizontalmente y el fondo se mueve a distintas velocidades para dar profundidad. |

## Qué observar en el Inspector

1. Selecciona una instancia de `Grunt` en `SampleScene` y abre el Prefab. Identifica los componentes compartidos y el alcance de patrulla ajustado por instancia. Los tres aparecen en el tramo inicial, en la plataforma alta y antes del salto final hacia el refugio.
2. Compara el `CapsuleCollider2D` del jugador, el `CompositeCollider2D` del terreno y el `BoxCollider2D` que funciona como trigger en el Grunt. El terreno sostiene al jugador. El trigger del Grunt detecta contacto y proyectiles sin bloquear el desplazamiento.
3. Selecciona `john_idle_0` y abre la ventana Animator. Observa los estados `Reposo`, `Carrera`, `Salto`, `Disparo`, `CarreraDisparo` y `Derrota`. La posición se resuelve con las físicas. Los clips solo cambian `SpriteRenderer.sprite`.
4. Selecciona `Interfaz > Vida`. Sus tres imágenes usan `life_unit` y `life_empty`, y el `RectTransform` ancla el conjunto a la esquina superior derecha. Los paneles centrales muestran un único resultado y el control para reiniciar.
5. Abre `BulletImpact` y el Animator de `Grunt`. El impacto usa `bullet_impact` y `snd_snap`. El daño del jugador usa `snd_hurt`, la derrota usa `snd_end_drums` y el Grunt usa `grunt_death` y `snd_blowup`. Las láminas nuevas en el Animator se cortaron a partir de las texturas del proyecto y usan filtrado `Point` para conservar los bordes del pixel art.

## Resultados técnicos en Play Mode

Unity 6000.3.21f1 ejecutó tres pruebas automatizadas. Las tres pasaron. El informe se guardó en [Mvp03PlayModeResults.xml](Logs/Mvp03PlayModeResults.xml).

| Prueba | Comprobaciones |
| --- | --- |
| Patrulla y combate | Tres enemigos con tres puntos, vuelta antes del borde, daño de uno por proyectil, consumo de la bala, efecto de impacto y eliminación tras el tercer disparo. |
| Daño y derrota | Indicador de 3 a 0, invulnerabilidad durante el contacto sostenido, derrota que bloquea los controles y reinicio con vida completa. |
| Recorrido y victoria | Animaciones de reposo, carrera, salto y disparo, seguimiento de cámara, cobertura del fondo, música activa, saltos del recorrido, victoria en el refugio y reinicios por R y por caída. |

## Validación manual en Play Mode

Estos pasos sirven para repasar la entrega en la vista Game y comprobar el sonido de oído.

- [ ] Al iniciar, se ven tres iconos llenos y no hay panel de resultado. Prueba una ventana estrecha y una ancha para comprobar la legibilidad del indicador y de los controles.
- [ ] Mueve a John en las dos direcciones con A/D o las flechas. Salta con Espacio y observa la orientación, las animaciones, el aterrizaje, los sonidos, el seguimiento de la cámara y el desplazamiento de ambos fondos.
- [ ] Dispara hacia ambos lados con F. Prueba quieto, corriendo y saltando. Comprueba el sonido de disparo y el efecto cuando una bala toca el terreno.
- [ ] Observa a los tres Grunts durante una ida y vuelta. Deben girar dentro de su tramo y permanecer en su plataforma.
- [ ] Dispara tres veces al mismo Grunt. Los dos primeros impactos deben dejarlo patrullando. El tercero debe detener el contacto, reproducir la animación de muerte y retirar al enemigo.
- [ ] Toca un enemigo. Debe bajar una sola unidad y John debe parpadear. Mantén el contacto o vuelve a tocarlo tras un segundo y comprueba que puede perder otra unidad.
- [ ] Agota las tres unidades. Comprueba el panel de derrota, el estado de John y el bloqueo de movimiento y disparo. Pulsa R y verifica que regresan los iconos llenos y los tres enemigos.
- [ ] Recorre el nivel, supera los saltos y entra al refugio con vida. Comprueba el mensaje de victoria y pulsa R. También puedes pulsar R durante una partida.
- [ ] Desde la salida, ve hacia la izquierda hasta caer. Comprueba que se recarga el nivel con la vida completa.

## Archivos de la entrega

| Cambio | Archivos |
| --- | --- |
| Scripts nuevos | `Assets/EnemyPatrol2D.cs`, `Assets/PlayerHealth.cs`, `Assets/JohnAnimation.cs` |
| Scripts modificados | `Assets/Bullet.cs`, `Assets/JohnMovement.cs`, `Assets/JohnShooting.cs`, `Assets/LevelFlow2D.cs` |
| Prefabs nuevos | `Assets/Prefabs/Grunt.prefab`, `Assets/Prefabs/BulletImpact.prefab` y sus `.meta` |
| Escena y proyectil actualizados | `Assets/Scenes/SampleScene.unity`, `Assets/Prefabs/Bullet.prefab` |
| Animaciones | Se amplió `Assets/SpriteSheets/player/john_idle_0 1.controller`. En `Assets/Animations/` se añadieron cinco clips de John, dos del Grunt, uno de impacto y los controladores de Grunt e impacto. |
| Importación de sprites | Se modificaron los `.meta` de `grunt_run`, `grunt_death`, `bullet_impact`, `john_run`, `john_run_shoot`, `john_jump`, `john_stand_shooting`, `john_defeated`, `life_unit` y `life_empty`. |
| Documentación | `GUIA_ESTUDIO.md` |

## Correspondencia académica

La tabla propone cinco ejes de revisión. Los enunciados oficiales de la rúbrica no estaban disponibles en el proyecto.

| Eje provisional | Evidencia para demostrarlo |
| --- | --- |
| 1. Diseño del nivel y objetivo | Recorrer el Tilemap, superar los desniveles y alcanzar el refugio. Mostrar cómo se distribuyeron los tres encuentros en el recorrido. |
| 2. Programación de mecánicas | Demostrar movimiento, salto, orientación y disparo. Explicar la cadencia, la pérdida de vida y la creación de balas desde el Prefab. |
| 3. Física 2D, colisiones y enemigos | Comparar los colliders sólidos con los triggers. Mostrar el giro al detectar un borde, los tres impactos por Grunt y el tiempo de invulnerabilidad de John. |
| 4. Recursos gráficos, animación y sonido | Mostrar las láminas de sprites propias del proyecto, sus clips en los Animator y los efectos audiovisuales de impacto, daño y muerte. |
| 5. Interfaz y flujo de la partida | Mostrar el HUD en 3, 2, 1 y 0 puntos, los paneles de victoria y derrota y el reinicio con R o por caída. |
