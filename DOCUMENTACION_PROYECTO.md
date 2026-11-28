# Documentación Técnica del Videojuego 2D: Block Breaker 2D

**Proyecto:** Block Breaker 2D  
**Ubicación:** `c:\Users\picaz\BlockBreaker_2D`  
**Motor Gráfico:** Unity 6 (6000.6.0f1)  
**Render Pipeline:** Universal 2D (URP)  
**Lenguaje de Programación:** C# (.NET / Mono Runtime)  
**Plataforma de Despliegue:** PC / Standalone (Windows)

---

## 2. Instalación y Configuración de Unity

### Pasos Realizados para Instalar Unity Hub
1. **Descarga del Instalador Oficial:**
   * Se ingresó al sitio web oficial de [Unity Download](https://unity.com/download) para descargar el instalador de **Unity Hub** para Windows (`UnityHubSetup.exe`).
2. **Ejecución y Términos de Licencia:**
   * Se ejecutó el instalador con privilegios administrativos, aceptando el acuerdo de licencia de usuario final (EULA).
   * Se seleccionó el directorio por defecto de instalación (`C:\Program Files\Unity Hub`).
3. **Inicio de Sesión y Licencia Personal:**
   * Al abrir Unity Hub, se inició sesión con la cuenta de Unity ID.
   * Se activó la licencia gratuita **Unity Personal** desde el menú *Preferences > Licenses > Add License*.

### Versión de Unity Utilizada
* **Versión Oficial:** `Unity 6000.0.6f1` (Unity 6 LTS).
* **Módulos Adicionales Seleccionados:**
  * *Microsoft Visual Studio Community / Visual Studio Code* (Editor de código C#).
  * *Windows Build Support (IL2CPP / Mono)* para exportación nativa a entornos Windows x64.
  * *Documentation* (referencia de API local sin conexión).

### Capturas de Pantalla del Proceso de Instalación
![Instalación de Unity Hub y Versión](Assets/Screenshots/Instalacion_UnityHub.png)
*(Espacio reservado: insertar captura de Unity Hub mostrando la versión 6000.0.6f1 instalada en la pestaña Installs).*

---

## 3. Creación y Configuración del Proyecto

### Tipo de Proyecto Seleccionado (2D)
* En Unity Hub se pulsó sobre **New Project**.
* Se seleccionó la plantilla oficial **2D (URP)** (*Universal Render Pipeline 2D*), optimizada con pipeline de renderizado moderno por capas de sprites, luces 2D y materiales basados en URP.

### Nombre del Proyecto
* **Nombre:** `BlockBreaker_2D`
* **Directorio de Trabajo:** `c:\Users\picaz\BlockBreaker_2D`

### Descripción de la Interfaz Inicial de Unity
La interfaz de Unity 6 se compone de los siguientes paneles fundamentales:
1. **Hierarchy (Jerarquía):** Vista en árbol que lista todos los `GameObjects` activos en la escena actual (cámaras, jugador, pelota, muros, bloques, UI).
2. **Scene View (Vista de Escena):** Espacio de trabajo tridimensional/bidimensional donde se posicionan, escalan y rotan visualmente los componentes del juego.
3. **Game View (Vista de Juego):** Ventana de previsualización que muestra la perspectiva exacta que verá el usuario final a través de la `Main Camera` (configurada en relación de aspecto 16:9).
4. **Inspector:** Panel contextual que despliega y permite ajustar los componentes asociados al `GameObject` seleccionado (`Transform`, `SpriteRenderer`, `BoxCollider2D`, scripts C#, etc.).
5. **Project / Assets (Explorador de Archivos):** Explorador de carpetas que contiene los recursos del proyecto (escenas, scripts, materiales, sprites, prefabs, fuentes).
6. **Console (Consola):** Ventana de diagnóstico donde se imprimen los registros de depuración (`Debug.Log`), advertencias y errores de compilación o ejecución.

### Configuración del Entorno de Trabajo y Organización de Elementos
Para garantizar escalabilidad, modularidad y orden en el proyecto, se configuró la siguiente estructura de directorios dentro de `Assets/`:
* `Assets/Scenes/`: Almacena las escenas del juego (`MainMenu.unity`, `level01.unity`, `level02.unity`, `level03.unity`, `GameOver.unity`, `Victory.unity`).
* `Assets/Scripts/`: Contiene los scripts controladores C# (`playerMovement.cs`, `ballMovement.cs`, `ballCollision.cs`, `GameManager.cs`, `MainMenuManager.cs`, `GameOverManager.cs`, `VictoryManager.cs`).
* `Assets/Sprites/`: Texturas gráficas para bloques, jugador, pelota y fondos.
* `Assets/Screenshots/`: Capturas de pantalla e ilustraciones técnicas para documentación.
* `Assets/Settings/`: Perfiles de renderizado Universal 2D Pipeline.

### Capturas de Pantalla
![Interfaz Inicial y Configuración de Proyecto](Assets/Screenshots/Entorno_Unity.png)
*(Espacio reservado: insertar captura de la interfaz de Unity con la estructura de carpetas de Assets y la vista de la escena).*

---

## 4. Desarrollo del Videojuego

### Descripción de los GameObjects que Conforman el Juego
El videojuego se basa en la arquitectura clásica de *Block Breaker / Arkanoid*, compuesta por los siguientes elementos:
1. **Main Camera:** Cámara ortográfica con proyección 2D, tamaño de vista ortográfica (Orthographic Size) en `5` y fondo oscuro de contraste.
2. **Player (Barra del Jugador):** Paleta controlada horizontalmente por el usuario mediante teclado. Posee un `SpriteRenderer`, un `BoxCollider2D` para devolver la pelota y un `Rigidbody2D` cinemático (`Kinematic`) que previene efectos de fricción o rotación física no deseada.
3. **Ball (Pelota):** Objeto esférico provisto de `SpriteRenderer`, `CircleCollider2D` con material físico elástico (`bounciness = 1`, `friction = 0`) y un `Rigidbody2D` dinámico (`Dynamic`) con gravedad cero (`gravityScale = 0`), lo que permite que conserve una velocidad constante en rebotes continuos.
4. **Borders (Muros Perimetrales):** Tres colisionadores estáticos (`BoxCollider2D`) ubicados a la izquierda (`x = -8.9`), derecha (`x = 8.9`) y parte superior (`y = 5.2`) del escenario para confinar la trayectoria de la pelota dentro de la pantalla.
5. **LoseTrigger (Zona de Caída):** Colisionador en la base del escenario (`y = -5.5`) configurado con `Is Trigger = true`. Al entrar en contacto con la pelota, detecta la derrota del jugador y carga de forma inmediata la escena `GameOver`.
6. **Blocks (Bloques Destructibles):** Elementos rectangulares organizados en formaciones estratégicas según el nivel. Cada bloque cuenta con `SpriteRenderer`, `BoxCollider2D` y la etiqueta `"Block"`.

### Explicación de la Organización de Objetos dentro de la Jerarquía
Los GameObjects se ordenan lógicamente para mantener un flujo limpio:
```text
Escena (ej. level01.unity)
├── Main Camera
├── Directional Light 2D
├── Borders
│   ├── LeftBorder
│   ├── RightBorder
│   └── TopBorder
├── LoseTrigger (Trigger inferior hacia GameOver)
├── Player (Paleta con playerMovement.cs)
├── Ball (Pelota con ballMovement.cs y ballCollision.cs)
├── GameManager (Supervisor de conteo de bloques y cambio de nivel/victoria)
└── Blocks
    ├── Block_01
    ├── Block_02
    └── ... (Bloques según el nivel)
```

### Descripción del Movimiento del Jugador (Barra)
* **Control Horizontal:** El jugador utiliza las teclas direccionales (flechas izquierda/derecha) o las teclas estándar `A` y `D` leídas mediante `Input.GetAxisRaw("Horizontal")`.
* **Delimitación de Pantalla (Clamping):** Para evitar que la paleta atraviese los límites laterales del escenario, se restringe matemáticamente su coordenada $X$ en el rango $[-7.5, 7.5]$ usando `Mathf.Clamp()`.

### Explicación del Movimiento de la Pelota
1. **Lanzamiento Inicial:** Al iniciar el nivel, la pelota se dispara hacia arriba en diagonal con un impulso predeterminado (`AddForce`), por ejemplo `(150, 300)`.
2. **Rebotes Físicos Constantes:** Gracias al material de física 2D sin fricción y restitución perfecta, la pelota conserva energía cinética.
3. **Mantenimiento de Velocidad:** El script `ballMovement.cs` normaliza en cada frame la velocidad del Rigidbody2D y la multiplica por la velocidad nominal del nivel (`speed`), asegurando que no se desacelere ni acelere infinitamente.

### Capturas de Pantalla de los Elementos y Funcionalidades
![GameObjects y Escenario en Unity](Assets/Screenshots/Desarrollo_GameObjects.png)
*(Espacio reservado: captura de la ventana Hierarchy y la paleta de jugador con sus componentes en el Inspector).*

---

## 5. Programación y Explicación de Scripts

A continuación se presentan los scripts C# desarrollados para el funcionamiento del videojuego, explicando detalladamente su función y directivas clave:

### 1. `playerMovement.cs`
**Función:** Controla el desplazamiento lateral de la paleta del jugador y restringe su posición dentro de los bordes del área visible.
```csharp
using UnityEngine;

public class playerMovement : MonoBehaviour
{
    [Header("Ajustes de Movimiento")]
    public float speed = 10f;
    public float xLimit = 7.5f;

    void Update()
    {
        float moveInput = Input.GetAxisRaw("Horizontal");
        transform.Translate(Vector3.right * moveInput * speed * Time.deltaTime);

        // Limitar la posición horizontal del jugador dentro de la pantalla
        float clampedX = Mathf.Clamp(transform.position.x, -xLimit, xLimit);
        transform.position = new Vector3(clampedX, transform.position.y, transform.position.z);
    }
}
```
* **Instrucciones Clave:**
  * `Input.GetAxisRaw("Horizontal")`: Devuelve un valor discreto $(-1, 0, 1)$ sin suavizado para respuesta inmediata del control.
  * `transform.Translate(...)`: Desplaza la barra en el eje $X$ multiplicando por `Time.deltaTime` para independencia de la tasa de cuadros (FPS).
  * `Mathf.Clamp(...)`: Impide que la paleta salga de los límites de la pantalla.

---

### 2. `ballMovement.cs`
**Función:** Proporciona el impulso inicial a la pelota al iniciar la escena y mantiene constante su velocidad durante toda la partida.
```csharp
using UnityEngine;

public class ballMovement : MonoBehaviour
{
    public float speed = 10f;
    public Vector2 initialForce = new Vector2(150f, 300f);
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.AddForce(initialForce);
    }

    void FixedUpdate()
    {
        // Asegurar que la velocidad vectorial mantenga una magnitud uniforme
        if (rb.linearVelocity.magnitude > 0)
        {
            rb.linearVelocity = rb.linearVelocity.normalized * speed;
        }
    }
}
```
* **Instrucciones Clave:**
  * `rb.AddForce(initialForce)`: Aplica el vector de fuerza oblicuo de arranque.
  * `rb.linearVelocity = rb.linearVelocity.normalized * speed`: Estandariza la velocidad en `FixedUpdate` para que la física sea predecible y uniforme.

---

### 3. `ballCollision.cs`
**Función:** Gestiona las colisiones de la pelota con los bloques (destrucción y notificación al `GameManager`), calcula el ángulo de rebote sobre la paleta según el punto de impacto, y detecta la caída en el `LoseTrigger`.
```csharp
using UnityEngine;
using UnityEngine.SceneManagement;

public class ballCollision : MonoBehaviour
{
    private GameManager gameManager;

    void Start()
    {
        gameManager = FindFirstObjectByType<GameManager>();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        // 1. Destrucción de Bloques
        if (collision.gameObject.CompareTag("Block"))
        {
            Destroy(collision.gameObject);
            if (gameManager != null)
            {
                gameManager.BlockDestroyed();
            }
        }
        // 2. Rebote dinámico sobre la paleta del jugador
        else if (collision.gameObject.CompareTag("Player"))
        {
            float hitFactor = (transform.position.x - collision.transform.position.x) / (collision.collider.bounds.size.x / 2f);
            Vector2 dir = new Vector2(hitFactor, 1).normalized;
            GetComponent<Rigidbody2D>().linearVelocity = dir * GetComponent<ballMovement>().speed;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // 3. Detección de pérdida (caída al fondo)
        if (other.CompareTag("LoseTrigger"))
        {
            SceneManager.LoadScene("GameOver");
        }
    }
}
```
* **Instrucciones Clave:**
  * `CompareTag("Block")`: Filtra colisiones con bloques destructibles para destruirlos y descontarlos.
  * `hitFactor`: Calcula la distancia relativa al centro de la paleta. Si golpea el extremo izquierdo la pelota rebota en ángulo hacia la izquierda; si golpea el extremo derecho, hacia la derecha.
  * `SceneManager.LoadScene("GameOver")`: Carga la interfaz de Game Over al tocar el fondo.

---

### 4. `GameManager.cs`
**Función:** Administra el conteo de bloques restantes en el nivel. Cuando el total llega a cero, gestiona la transición al siguiente nivel, o si se completó el Nivel 3, carga la pantalla de **Victoria Total**.
```csharp
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    private int remainingBlocks;

    void Start()
    {
        remainingBlocks = GameObject.FindGameObjectsWithTag("Block").Length;
        Debug.Log("Bloques iniciales en escena: " + remainingBlocks);
    }

    public void BlockDestroyed()
    {
        remainingBlocks--;
        Debug.Log("Bloques restantes: " + remainingBlocks);

        if (remainingBlocks <= 0)
        {
            LoadNextLevel();
        }
    }

    void LoadNextLevel()
    {
        string currentScene = SceneManager.GetActiveScene().name;

        if (currentScene == "level01")
        {
            SceneManager.LoadScene("level02");
        }
        else if (currentScene == "level02")
        {
            SceneManager.LoadScene("level03");
        }
        else if (currentScene == "level03")
        {
            // Completado el nivel 3: pasar a la pantalla de Victoria
            SceneManager.LoadScene("Victory");
        }
    }
}
```
* **Instrucciones Clave:**
  * `GameObject.FindGameObjectsWithTag("Block").Length`: Inicializa dinámicamente el conteo de bloques al inicio de cada nivel sin necesidad de conteos manuales.
  * `LoadNextLevel()`: Conduce el flujo de progreso secuencial (`level01` -> `level02` -> `level03` -> `Victory`).

---

### 5. `MainMenuManager.cs`
**Función:** Controla el menú principal con estética Cyber Neon, permitiendo comenzar la partida desde el Nivel 1, seleccionar directamente cualquier nivel (1, 2 o 3) y salir de la aplicación.
```csharp
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    public void PlayGame()
    {
        SceneManager.LoadScene("level01");
    }

    public void LoadLevel1()
    {
        SceneManager.LoadScene("level01");
    }

    public void LoadLevel2()
    {
        SceneManager.LoadScene("level02");
    }

    public void LoadLevel3()
    {
        SceneManager.LoadScene("level03");
    }

    public void QuitGame()
    {
        Debug.Log("Saliendo del juego...");
        Application.Quit();
    }
}
```

---

### 6. `GameOverManager.cs`
**Función:** Administra las acciones de la pantalla de derrota (reintentar el nivel, volver al menú o salir).
```csharp
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverManager : MonoBehaviour
{
    public void RetryGame()
    {
        SceneManager.LoadScene("level01");
    }

    public void LoadMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void QuitGame()
    {
        Debug.Log("Saliendo del juego...");
        Application.Quit();
    }
}
```

---

### 7. `VictoryManager.cs` (Nuevo Componente de Victoria)
**Función:** Gobierna la nueva pantalla de **¡Victoria Total!**, desplegando opciones para reiniciar el juego completo, regresar al menú principal o salir.
```csharp
using UnityEngine;
using UnityEngine.SceneManagement;

public class VictoryManager : MonoBehaviour
{
    public void PlayAgain()
    {
        SceneManager.LoadScene("level01");
    }

    public void LoadMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void QuitGame()
    {
        Debug.Log("Saliendo del juego...");
        Application.Quit();
    }
}
```

### Capturas de Pantalla de los Scripts en Unity
![Scripts en Unity](Assets/Screenshots/Scripts_Inspector.png)
*(Espacio reservado: insertar capturas de pantalla de los scripts asignados a los objetos en Unity).*

---

## 6. Creación de Niveles

El proyecto cuenta con 3 niveles con diseños estructurales y curvas de dificultad totalmente diferenciadas:

```
+-----------------------------------------------------------------------------------+
| COMPARATIVA TÉCNICA DE LOS 3 NIVELES                                             |
+---------+------------------------------+---------+-----------+--------------------+
| Nivel   | Estructura Arquitectónica    | Bloques | Velocidad | Impulso Inicial    |
+---------+------------------------------+---------+-----------+--------------------+
| Nivel 1 | Columnas Gemelas y Puente    | 18      | 10.0      | (150, 300)         |
| Nivel 2 | Diamante Flotante Satelital  | 24      | 11.0      | (185, 370)         |
| Nivel 3 | Slalom Fortress (Zigzag)     | 34      | 12.0      | (225, 450)         |
+---------+------------------------------+---------+-----------+--------------------+
```

---

### Nivel 1: Columnas Gemelas y Puente (Dificultad Fácil)
* **Arquitectura:**
  * **Puente Superior:** Fila continua de 7 bloques verdes en $y = 3.6$ que abarca desde $x = -3.6$ hasta $x = 3.6$.
  * **Columnas Gemelas:** Dos torres verticales laterales de 4 bloques azules cada una en $x = -6.0$ y $x = 6.0$ (alturas $y \in [1.2, 3.6]$).
  * **Núcleo Central:** 3 bloques amarillos flotantes en $y = 2.0$.
* **Mecánica:** Espacio amplio para predecir el rebote. Los corredores abiertos permiten al jugador calcular trayectorias de forma intuitiva.
* **Total de Bloques:** 18 bloques.
* **Velocidad de Pelota:** 10.0 | **Fuerza Inicial:** (150, 300).

![Nivel 1 - Columnas Gemelas y Puente](Assets/Screenshots/Level01.png)

---

### Nivel 2: Diamante Flotante con Satélites (Dificultad Media)
* **Arquitectura:**
  * **Rombo Concéntrico:** 18 bloques en formación de diamante con vértices superior en $(0, 3.8)$ e inferior en $(0, 0.6)$, flanqueado por anillos de bloques naranjas y rojos.
  * **Satélites Orbitales:** Dos barreras verticales de 3 bloques cian a los extremos del escenario ($x = \pm 7.2$).
* **Mecánica:** El diamante genera ángulos agudos de rebote imprevistos que desvían la pelota rápidamente hacia los bordes.
* **Total de Bloques:** 24 bloques.
* **Velocidad de Pelota:** 11.0 | **Fuerza Inicial:** (185, 370).

![Nivel 2 - Diamante Flotante con Satélites](Assets/Screenshots/Level02.png)

---

### Nivel 3: Slalom Fortress / Laberinto en Zigzag (Dificultad Difícil)
* **Arquitectura:**
  * **Techo Blindado:** Fila continua de 11 bloques carmesí en $y = 4.0$ que cubre todo el ancho horizontal.
  * **Barrera Superior Abierta a la Derecha:** Fila de 8 bloques púrpura en $y = 2.8$ dejando una abertura en el extremo derecho.
  * **Barrera Intermedia Abierta a la Izquierda:** Fila de 8 bloques ámbar en $y = 1.6$ dejando una abertura en el extremo izquierdo.
  * **Filtro de Rebote Inferior:** 7 bloques plateados en $y = 0.4$ con túnel central.
* **Mecánica:** La pelota debe filtrarse a través de un circuito tipo slalom en zigzag. Una vez que la pelota penetra el laberinto, rebota intensamente a gran velocidad (12.0) entre las capas de bloques.
* **Total de Bloques:** 34 bloques.
* **Velocidad de Pelota:** 12.0 | **Fuerza Inicial:** (225, 450).

![Nivel 3 - Slalom Fortress](Assets/Screenshots/Level03.png)

---

## 7. Interfaces de Usuario (UI)

El proyecto cuenta con un sistema integral de interfaces gráficas totalmente rediseñado con estética de **Terminal de Comando Mecha / Cockpit Arcade Futurista**, alejándose por completo del estilo genérico y minimalista del proyecto base:

---

### 7.1. Menú Principal (`MainMenu.unity` - Tema Hyper Void Command)
* **Diseño Visual:** Estilo visual *Sci-Fi Mecha Terminal* con fondo espacio obsidiana (`#0a0d17`), panel central de cabina retroiluminado con halo cian eléctrico (`#00f0ff`) y acentos en dorado solar (`#ffcc32`).
* **Componentes de la Interfaz:**
  * **Insignia Superior:** `[ PROTOCOLO DE DEFENSA PLANETARIA // V2.0 ]` en cian brillante.
  * **Título Principal:** `HYPER VOID` en tipografía dorada de alto impacto con efecto de resplandor.
  * **Subtítulo Operativo:** `OPERACIÓN BREAKOUT: DESTRUCCIÓN DE ENJAMBRES`.
  * **Divisor Luminiscente:** Barra horizontal de división con acento neón.
  * **Selector de Sector (Dificultades):** 3 chips / tarjetas horizontales independientes con códigos cromáticos funcionales:
    * `[ 01 · FÁCIL ]` en tono verde esmeralda (`#046647`).
    * `[ 02 · MEDIO ]` en tono ámbar solar (`#99610d`).
    * `[ 03 · DIFÍCIL ]` en tono carmesí láser (`#8c1a29`).
  * **Botón de Acción Principal:** `▶ INICIAR CAMPAÑA TOTAL` de ancho extendido y contraste cian (`#0084d1`).
  * **Botón Secundario:** `✕ ABANDONAR TERMINAL` en grafito oscuro con texto en rosa tenue.
  * **Leyenda Inferior:** `CONTROLES: [A] [D] / FLECHAS: DESPLAZAMIENTO • ESPACIO: LANZAMIENTO`.
* **Funcionamiento:** Administrado por `MainMenuManager.cs`.

![Menú Principal](Assets/Screenshots/MainMenu.png)

---

### 7.2. Pantalla de Game Over (`GameOver.unity` - Tema Alerta Crítica)
* **Diseño Visual:** Atmósfera de emergencia militar y alerta roja con fondo en obsidiana carmesí (`#12080a`), panel de advertencia con borde resplandeciente en rojo de peligro (`#ff2d41`) y banda decorativa superior.
* **Componentes de la Interfaz:**
  * **Insignia de Alerta:** `⚠ ALERTA CRÍTICA // LÍNEA DE CONTENCIÓN VIOLADA ⚠` en rojo intenso.
  * **Título de Emergencia:** `MISIÓN FALLIDA` en tipografía de 50 ptos.
  * **Diagnóstico de Pérdida:** `LA PELOTA HA CAÍDO AL VACÍO • PALETA DESACTIVADA`.
  * **Tarjeta de Telemetría:** `DIAGNÓSTICO: REINTENTO INMEDIATO DISPONIBLE` en caja de estado ámbar.
  * **Botón de Reintento Primario:** `↻ REINTENTAR SECTOR` en carmesí encendido (`#d22332`), recargando el nivel exacto donde se produjo la derrota.
  * **Botón de Retorno:** `⌂ CENTRO DE COMANDO (MENÚ)` en azul índigo (`#2d375f`).
  * **Botón de Salida:** `✕ FINALIZAR EJECUCIÓN` en carbón oscuro.
* **Funcionamiento:** Administrado por `GameOverManager.cs`.

![Interfaz de Game Over](Assets/Screenshots/GameOver.png)

---

### 7.3. Pantalla de Victoria (`Victory.unity` - Tema Protocolo Cumplido)
* **Diseño Visual:** Estilo triunfal en verde esmeralda profundo (`#08140e`) con detalles dorados de condecoración (`#ffd700`) y resplandor festivo.
* **Activación Automática:** Se carga automáticamente cuando el jugador destruye el último bloque del **Nivel 3** mediante la llamada en `GameManager.cs`.
* **Componentes de la Interfaz:**
  * **Insignia Triunfal:** `★ SECTORES DESPEJADOS // PROTOCOLO COMPLETADO ★` en oro estelar.
  * **Título:** `¡VICTORIA TOTAL!` en dorado radiante.
  * **Mensaje:** `TODAS LAS FORMACIONES DE BLOQUES HAN SIDO DESTRUIDAS`.
  * **Tarjeta de Evaluación:** `CALIFICACIÓN DE OPERACIÓN: RANGO S · 100% EFICIENCIA`.
  * **Botones:** `★ JUGAR OTRA VEZ (NIVEL 1)`, `⌂ CENTRO DE COMANDO (MENÚ)` y `✕ FINALIZAR EJECUCIÓN`.
* **Funcionamiento:** Administrado por `VictoryManager.cs`.

![Pantalla de Victoria](Assets/Screenshots/Victory.png)

---

## 8. Configuración de Escenas en el Build (Build Settings)

Para que la navegación entre escenas y el flujo del juego funcione adecuadamente, las 6 escenas se encuentran registradas en `EditorBuildSettings.asset` en el siguiente orden de índice:

| Índice | Escena | Función |
| :---: | :--- | :--- |
| **0** | `Assets/Scenes/MainMenu.unity` | Menú de bienvenida y selector de niveles |
| **1** | `Assets/Scenes/level01.unity` | Nivel 1: Columnas Gemelas y Puente |
| **2** | `Assets/Scenes/level02.unity` | Nivel 2: Diamante Flotante con Satélites |
| **3** | `Assets/Scenes/level03.unity` | Nivel 3: Slalom Fortress |
| **4** | `Assets/Scenes/GameOver.unity` | Pantalla de derrota al caer al vacío |
| **5** | `Assets/Scenes/Victory.unity` | Pantalla de triunfo al completar el Nivel 3 |
