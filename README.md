# TP-Videojuegos

Trabajo práctico final de la materia de videojuegos (ITBA, segundo cuatrimestre de 2022): un juego 3D en Unity
con menú principal, pantalla de carga, niveles, pantalla final y ranking. El código (`Assets/Scripts`) aplica los
patrones de diseño vistos en la materia: Command, Factory, Flyweight, Strategy y una cola de eventos.

## Abrir el proyecto

Requiere Unity 2021.3.8f1 (o otra 2021.3 LTS). Abrir la carpeta del repositorio desde Unity Hub y empezar por la escena
`Assets/Scenes/Main Menu.unity`.

## Cómo se juega

Llegan oleadas de zombis, cada una con uno más que la anterior. Cada zombi vale 1 punto. Cada 5 oleadas aparece además
un jefe (un esqueleto) que vale 5: acelera a los zombis y no recibe daño mientras quede alguno. La partida termina al
perder las 3 vidas.

| Tecla | Acción |
| --- | --- |
| W A S D | Moverse |
| Mouse | Apuntar |
| Click izquierdo (mantener) | Disparar |
| 1, 2, 3 | Cambiar de arma |
| I | Activar o desactivar la invencibilidad |

Con 1 punto aparece una caja con la escopeta, y con 4, una con la ametralladora; se recogen pasando por encima.

## Ranking

Al terminar la partida se puede guardar el puntaje con un nombre. Va a una base SQLite (`GameDb.s3db`) en la carpeta de
datos del jugador que da Unity (`Application.persistentDataPath`; en Windows,
`%USERPROFILE%\AppData\LocalLow\DefaultCompany\TP-Videojuegos`). El `sqlite3.dll` incluido es solo para Windows de
64 bits.

## Integración continua

GitHub Actions compila los scripts con el compilador y las DLL de UnityEngine de la imagen `unityci/editor` de la misma
versión de Unity, sin abrir Unity (no hace falta licencia), y prueba el ranking (`Tests/RankingTests.cs`) con el Mono
del editor. El juego en sí no se prueba.

## Licencia

El código está bajo la [licencia MIT](LICENSE). Los assets de terceros (modelos, texturas, cielos y efectos en
`Assets/Downloaded`, `Assets/SciFiWarriorPBRHPPolyart` y `Assets/Standard Assets`) mantienen sus propias licencias.
