# Seminario: Mundos virtuales. Introducción a la programación de gráficos 3D.

## Progreso del seminario

- [x] 1. Funciones de Transform
- [x] 2-3. Secuencias A y B
- [x] 4. TransformPoint
- [ ] 5. Esfera recortada por el near plane
- [ ] 6. Esfera fuera del near plane
- [ ] 7. FOV y Dolly Zoom
- [x] 8. Proyección ortográfica
- [ ] 9. Rotaciones con Quaternion
- [x] 10-11. Matrices de proyección
- [x] 12. Matriz local → mundo
- [x] 13. Matriz de vista y signo de Z
- [x] 14. Script MVP
- [x] 15. Rotación en Start
- [x] 16. Matriz de modelo
- [ ] 17. Escena y script de depuración
- [x] 18. Pipeline del vértice
- [ ] 19. Matrices dinámicas

## PREGUNTAS

### 1. ¿Qué funciones y propiedades se pueden usar en los scripts de Unity para llevar a cabo traslaciones, rotaciones y escalados tanto en espacio local como en espacio global?

| Operación | Espacio local | Espacio global |
|---|---|---|
| Traslación | `transform.Translate(v, Space.Self)`, `localPosition` | `transform.Translate(v, Space.World)`, `position` |
| Rotación | `transform.Rotate(e, Space.Self)`, `localRotation`, `localEulerAngles` | `transform.Rotate(e, Space.World)`, `rotation`, `eulerAngles`, `RotateAround()` |
| Escalado | `localScale` | `lossyScale` (solo lectura, aproximada) |

Otras funciones útiles: `LookAt()`, `TransformPoint/Direction/Vector` y sus inversas `InverseTransformPoint/...`.

### 2. Supón que aplicas las siguientes dos secuencias de transformaciones a un objeto en Unity mediante script:
   - **Secuencia A:** Escala el objeto al doble en el eje X (`Vector3(2, 1, 1)`) y posteriormente aplícale una rotación de 45º respecto al eje Z.
   - **Secuencia B:** Rota el objeto 4º respecto al eje Z y posteriormente aplícale un escalado al doble en el eje X (`Vector3(2, 1, 1)`).

### 3. ¿Obtendrías el mismo resultado en ambos casos? Justifica la respuesta geométricamente y mediante el álgebra matricial de transformaciones afines.

**No se obtiene el mismo resultado**, porque el producto de matrices no es conmutativo.
Con S = diag(2,1,1) y R = R_z(45º) (c = s = 0,7071), y recordando que la primera operación es la matriz de más a la derecha (p' = M·p):

- **A (escalar y luego rotar):** `R·S = [[1,41, −0,71], [1,41, 0,71]]`
- **B (rotar y luego escalar):** `S·R = [[1,41, −1,41], [0,71, 0,71]]`

**Geométricamente:**
- En A el objeto se estira en su eje X local y después gira completo, así que mantiene los ángulos rectos.
- En B el objeto gira y después se estira en el eje X **global**, lo que produce **cizallamiento (shear)** y deforma el objeto.

En Unity, un único `Transform` compone siempre `T·R·S`, así que en un solo objeto el resultado es el de A. El caso B solo aparece con un padre rotado y un hijo con escala no uniforme.

### 4. Dado un objeto con `Position (2, 0, -5)` y `Rotation (0, 90, 0)` en el Inspector, ¿cómo puedes calcular mediante código las coordenadas globales de un punto definido en su espacio local como P<sub>local</sub>=(1,1,1)? Indica la función específica de Unity que realiza esta operación.

```csharp
Vector3 pGlobal = transform.TransformPoint(new Vector3(1, 1, 1));
```

Cálculo manual: la rotación de 90º en Y transforma (1,1,1) en (1,1,−1). Sumando la posición (2,0,−5):

**P_global = (3, 1, −6)**

5. Sitúa una esfera de radio 1 en el campo de visión de la cámara y configura mediante script el volumen de vista (frustum) de modo que quede recortada parcialmente por el plano de corte cercano (*Near Clip Plane*).

6. Sitúa una esfera de radio 1 en el campo de visión de la cámara y configura mediante script el volumen de vista (frustum) de modo que quede recortada parcialmente por el plano de corte cercano (*Near Clip Plane*).

7. ¿Cómo puedes modificar por código el ángulo de visión de la cámara en proyección en perspectiva? ¿Qué efecto visual produce disminuir significativamente dicho ángulo compensándolo con el alejamiento físico de la cámara respecto al objeto (efecto *Dolly Zoom*)?

### 8. Es correcta la siguiente afirmación: *"Para realizar la proyección al espacio 2D, en el inspector de la cámara, cambiaremos el valor de projection, asignándole el valor de orthographic"*. Indicar cómo se realiza esta misma operación desde un script en C#.

La afirmación **es correcta**: en el Inspector se cambia `Projection` a `Orthographic`. Desde script:

```csharp
cam.orthographic = true;
cam.orthographicSize = 5f; // mitad de la altura visible
```

9. Especifica cómo realizar las siguientes operaciones de rotación utilizando exclusivamente la estructura Quaternion (evitando Transform.Rotate o el uso de ángulos de Euler directos):
   - Una rotación de 60º alrededor del eje Y global.
   - Orientar el eje frontal de un objeto hacia un punto objetivo en el espacio.
   - Una interpolación esférica suave entre dos orientaciones.

### 10. ¿Cómo puedes averiguar la matriz de proyección en perspectiva que se ha usado para proyectar la escena al último frame renderizado desde la API de Unity?

### 11. ¿Cómo puedes averiguar la matriz de proyección ortográfica que se ha usado para proyectar la escena al último frame renderizado desde la API de Unity?

Ambas se obtienen con la misma propiedad, que devuelve la matriz de perspectiva u ortográfica según `cam.orthographic`:

```csharp
Matrix4x4 P = Camera.main.projectionMatrix;
```

Para la última renderizada, se lee dentro de `OnPreRender` o `RenderPipelineManager.beginCameraRendering` (URP/HDRP). La versión enviada a la GPU es `GL.GetGPUProjectionMatrix(P, false)`.

### 12. ¿Cómo puedes obtener la matriz de transformación entre el sistema de coordenadas local de un objeto y el sistema mundial (World)?

```csharp
Matrix4x4 M = transform.localToWorldMatrix;
```

La inversa es `transform.worldToLocalMatrix`.

### 13. ¿Cómo puedes obtener la matriz para cambiar al sistema de referencia de vista (Camera/View space)? ¿Por qué los valores del eje Z cambian de signo en este espacio respecto al espacio mundial?

```csharp
Matrix4x4 V = Camera.main.worldToCameraMatrix;
```

**Por qué cambia el signo de Z:** el mundo de Unity es levógiro (left-handed) y la cámara mira hacia **+Z**. El espacio de vista usa la convención de OpenGL, dextrógira (right-handed), con la cámara mirando hacia **−Z**. Se invierte Z, de modo que los puntos delante de la cámara tienen z negativa en el espacio de vista.

### 14.  Escribe un script en Unity que calcule la matriz completa de transformación modelo-vista-proyección (*M * V * P*) para un objeto determinado en la escena y la muestre por consola.

```csharp
using UnityEngine;

public class MVPDebug : MonoBehaviour
{
    public Transform objeto;   // el cubo
    public Camera cam;         // si se deja vacío, usa la cámara principal

    void Start()
    {
        if (cam == null) cam = Camera.main;

        Matrix4x4 M = objeto.localToWorldMatrix;   // Modelo: local → mundo
        Matrix4x4 V = cam.worldToCameraMatrix;     // Vista: mundo → cámara
        Matrix4x4 P = cam.projectionMatrix;        // Proyección: cámara → clip

        Matrix4x4 MVP = P * V * M;   // se aplica primero M, luego V y al final P

        Debug.Log("M (modelo):\n" + M);
        Debug.Log("V (vista):\n" + V);
        Debug.Log("P (proyección):\n" + P);
        Debug.Log("MVP = P * V * M:\n" + MVP);
    }
}
```

<img width="349" height="374" alt="image" src="https://github.com/user-attachments/assets/33f8280f-27da-4160-90a9-297418fd9af8" />

<img width="365" height="374" alt="image" src="https://github.com/user-attachments/assets/f8afd16a-795a-418e-8418-feac8f353c97" />

<img width="371" height="375" alt="image" src="https://github.com/user-attachments/assets/33c641f7-956c-4048-9110-674609a043b1" />

<img width="355" height="373" alt="image" src="https://github.com/user-attachments/assets/2576ef84-4b04-4f17-b7b3-31ff84a61c54" />

### 15. Aplica una rotación en el `Start` de uno de los objetos de la escena y muestra en la consola o pantalla la matriz de cambio al sistema de referencias mundial resultante.

```csharp
using UnityEngine;

public class RotacionStart : MonoBehaviour
{
    void Start()
    {
        Debug.Log("Matriz ANTES de rotar:\n" + transform.localToWorldMatrix);

        transform.Rotate(0f, 45f, 0f, Space.World);

        Debug.Log("Matriz DESPUÉS de rotar:\n" + transform.localToWorldMatrix);
    }
}
```

<img width="360" height="270" alt="image" src="https://github.com/user-attachments/assets/97073356-1a40-4371-b60d-48c6df6203eb" />

<img width="415" height="272" alt="image" src="https://github.com/user-attachments/assets/16365c6e-ddc4-41e9-9e65-21cab070e3eb" />

### 16. Explicita la matriz de transformación de modelo (M) 4×4 correspondiente a un objeto cuyo `Transform` en el Inspector indica: `Position (3, 1, 1)`, `Rotation (0, 0, 0)` y `Scale (2, 2, 2)`. Realiza la multiplicación matricial sobre el punto local P=(0.5,0.5,0.5) para obtener sus coordenadas en el espacio de mundo.

M = T·R·S con R = I:

```
M = | 2  0  0  3 |
    | 0  2  0  1 |
    | 0  0  2  1 |
    | 0  0  0  1 |
```

M · (0,5; 0,5; 0,5; 1)ᵀ = (2·0,5+3; 2·0,5+1; 2·0,5+1; 1) = **(4, 2, 2)**

17. Crea una escena en Unity con los siguientes elementos: cámara principal, plano base (como suelo) y tres cubos de distinto color (rojo, verde, azul) colocados en posiciones distintas en el espacio. Realiza un script de depuración adjunto a la cámara que permita visualizar en consola o en pantalla las matrices de transformación (Model, View, Projection) y sus resultados aplicados sobre un vértice de cada cubo.

### 18. Dibuja en un programa de edición gráfica o diagrama el recorrido de las coordenadas de un vértice específico del cubo rojo a lo largo del pipeline gráfico: Local→World→Camera/View→Clip Space→NDC→Viewport/Screen

    Indica cómo cambia su valor en cada espacio y aplica la transformación manualmente a un punto (por ejemplo, el vértice `(0.5,0.5,0.5)` registrando los resultados paso a paso.

**Supuestos:** cubo con el Transform del ejercicio 16; cámara en (0,1,−10) mirando a +Z, FOV 60º, aspect 16:9, near 0,3, far 1000, pantalla 1920×1080.

```
Local ──M──▶ World ──V──▶ View ──P──▶ Clip ──÷w──▶ NDC ──viewport──▶ Screen
```

| Espacio | Operación | Valor |
|---|---|---|
| Local | vértice original | (0,5; 0,5; 0,5) |
| World | M·p | (4; 2; 2) |
| View | (x−0, y−1, −(z+10)) | (4; 1; −12) |
| Clip | P·v (f = 1,732) | (3,897; 1,732; 11,407; w = 12) |
| NDC | dividir entre w | (0,3248; 0,1443; 0,9506) |
| Screen | ((x·0,5+0,5)·1920, (y·0,5+0,5)·1080) | **(1271,8; 617,9) px** |

Todas las componentes NDC están en [−1, 1], así que el vértice es visible.

19.  En la escena del ejercicio 16, mueve o rota uno de los cubos y muestra cómo cambian los valores de su matriz de modelo. Rota la cámara y muestra cómo se modifica la matriz de vista. Cambia entre proyección ortográfica y perspectiva en tiempo de ejecución y compara las diferencias numéricas de los elementos de la matriz de proyección.
